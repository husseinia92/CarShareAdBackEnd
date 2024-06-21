using CarShareAd.Enums;
using CarShareAd.Tablets;
using CarShareAd.TabletsHealth;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;
using Volo.Abp.TextTemplating;

namespace CarShareAd.TabletsLockMode
{
    [Authorize]
    [RemoteService(IsEnabled = true)]
    public class TabletLockModeMobileAppService : CarShareAdAppService, ITabletLockModeMobileAppService
    {
        private readonly IRepository<Tablet, Guid> _tabletRepository;
        private readonly IEmailSender _emailSender;
        private readonly ITemplateRenderer _templateRenderer;
        private readonly ISettingManager _settingManager;

        public TabletLockModeMobileAppService(IRepository<Tablet, Guid> tabletRepository, IEmailSender emailSender,
                                      ITemplateRenderer templateRenderer, ISettingManager settingManager)
        {
            _tabletRepository = tabletRepository;
            _emailSender = emailSender;
            _templateRenderer = templateRenderer;
            _settingManager = settingManager;
        }

        public async Task<bool> NotifyLockModeAsync(TabletsLockModeNotifyDto input)
        {
            var tablet = await _tabletRepository
                            .FirstOrDefaultAsync(e => e.Id == input.TabletId && !e.IsDeleted)
                            ?? throw new InvalidTabletIdException();
            tablet.LockModeStatus = LockModeStatus.Locked;
            tablet.LockUnlockModeDate = DateTime.Now;
            return true;
        }

        public async Task<bool> ValidateUnlockModeAsync(TabletsLockModeValidateDto input)
        {
            var settings = await _settingManager.GetAllConfigurationAsync();


            throw new NotImplementedException();
        }
    }
}
