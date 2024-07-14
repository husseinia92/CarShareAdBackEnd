using CarShareAd.Emailing;
using CarShareAd.Enums;
using CarShareAd.LockModeFailedTrials;
using CarShareAd.Tablets;
using CarShareAd.Vehicles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.TextTemplating;

namespace CarShareAd.TabletsLockMode
{
    [Authorize]
    [RemoteService(IsEnabled = false)]
    public class TabletLockModeMobileAppService : CarShareAdAppService, ITabletLockModeMobileAppService
    {
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        private readonly IEmailSender _emailSender;
        private readonly ITemplateRenderer _templateRenderer;
        private readonly IConfiguration _configuration;
        private readonly IRepository<LockModeFailedTrial, Guid> _lockModeFailedTrialRepository;
        private readonly IRepository<Vehicle, Guid> _vehicleRepository;

        public TabletLockModeMobileAppService(IRepository<Tablet, Guid> tabletRepository, IEmailSender emailSender,
                                      ITemplateRenderer templateRenderer, IConfiguration configuration, 
                                      IRepository<LockModeFailedTrial, Guid> lockModeFailedTrialRepository,
                                      IRepository<Vehicle, Guid> vehicleRepository)
        {
            _tabletRepository = tabletRepository;
            _emailSender = emailSender;
            _templateRenderer = templateRenderer;
            _configuration = configuration;
            _lockModeFailedTrialRepository = lockModeFailedTrialRepository;
            _vehicleRepository = vehicleRepository;
        }

        public async Task<bool> NotifyLockModeAsync(TabletsLockModeNotifyDto input)
        {
            var tablet = await _tabletRepository.GetAsync(input.TabletId) ?? throw new InvalidTabletIdException();
            var vehicle = await _vehicleRepository.GetAsync(tablet.VehicleId) ?? throw new InvalidVehicleIdException();
            if (vehicle.Status == DriverStatus.InActive) 
            {
                throw new InvalidVehicleStatusException();
            }
            tablet.LockModeStatus = LockModeStatus.Locked;
            tablet.LockUnlockModeDate = DateTime.Now;
            tablet.Status = TabletStatus.Active;
            return true;
        }

        public async Task<bool> ValidateUnlockModeAsync(TabletsLockModeValidateDto input)
        {
            var tablet = await _tabletRepository.GetAsync(input.TabletId) ?? throw new InvalidTabletIdException();
            if (!tablet.EnableUnlockMode) throw new UnlockTabletModeIsDisabledException();

            DateTime currentDate = DateTime.Now;
            int.TryParse(_configuration["TabletsLockMode:BlockAfterFailedTrialsCount"],
                out int blockAfterFailedTrialsCount);
            if (blockAfterFailedTrialsCount <= 0) blockAfterFailedTrialsCount = 2;
            int.TryParse(_configuration["TabletsLockMode:PeriodToCheckForFailedTrialsInDays"],
                out int periodToCheckForFailedTrialsInDays);
            if (periodToCheckForFailedTrialsInDays <= 0) periodToCheckForFailedTrialsInDays = 30;

            var failedTrials = await _lockModeFailedTrialRepository
                .CountAsync(e => e.TabletId == input.TabletId && !e.IsDeleted
                && e.CreationTime >= currentDate.AddDays(-periodToCheckForFailedTrialsInDays));
            if (failedTrials >= blockAfterFailedTrialsCount)
                throw new UnlockTabletModeIsBlockedException();

            string password = _configuration["TabletsLockMode:UnlockPassword"]!;
            bool success = false;
            var vehicle = await _vehicleRepository.GetAsync(tablet.VehicleId);
            var model = new
            {
                uniquenumber = tablet.UniqueNumber,
                drivername = vehicle.DriverName,
                driverphonenumber = vehicle.DriverPhoneNumber,
                vehicleuniquenumber = vehicle.UniqueNumber,
                currentdate = currentDate.ToString(),
                failedtrials = failedTrials + 1,
                failedtrialsperioddays = periodToCheckForFailedTrialsInDays
            };

            List<string> adminEmails = [.. _configuration.GetSection("AdminNotificationEmails").Value!.Split(',')];
            if (input.Password == password)
            {
                success = true;
                tablet.LockModeStatus = LockModeStatus.Unlocked;
                tablet.LockUnlockModeDate = currentDate;
                tablet.Status = TabletStatus.InActive;
                var text = await _templateRenderer.RenderAsync(EmailTemplates.NotifySuccessUnlockTablet, model);
                foreach ( var adminEmail in adminEmails )
                {
                    await _emailSender.SendAsync(adminEmail, "Important - Tablet Unlocked Successfully", text);
                }

                bool.TryParse(_configuration["TabletsLockMode:DeleteFailedTrialsAfterSuccessfulUnlock"],
                out bool deleteFailedTrialsAfterSuccessfulUnlock);
                if (deleteFailedTrialsAfterSuccessfulUnlock) 
                {
                    var queryable = await _lockModeFailedTrialRepository.GetQueryableAsync();
                    var query = queryable.Where(e => e.TabletId == input.TabletId
                        && e.CreationTime >= DateTime.Now.AddDays(-periodToCheckForFailedTrialsInDays));
                    var failedLockTrials = await AsyncExecuter.ToListAsync(query);
                    await _lockModeFailedTrialRepository.DeleteManyAsync(failedLockTrials);
                }
            }
            else 
            {
                await _lockModeFailedTrialRepository.InsertAsync(new LockModeFailedTrial()
                {
                    TabletId = input.TabletId,
                    CreationTime = currentDate
                }, true);

                string template = failedTrials + 1 < blockAfterFailedTrialsCount
                    ? EmailTemplates.NotifyFailedUnlockTablet
                    : EmailTemplates.NotifyUnlockTabletModeBlock;

                string subject = failedTrials + 1 < blockAfterFailedTrialsCount
                    ? "Important - Tablet Unlock Mode Failed"
                    : "Important - Tablet Unlock Mode Blocked";

                var text = await _templateRenderer.RenderAsync(template, model);
                foreach (var adminEmail in adminEmails)
                {
                    await _emailSender.SendAsync(adminEmail, subject, text);
                }
            }

            return success;
        }
    }
}
