using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace CarShareAd.Advertisers
{
    public class AdvertiserAppService :
        CrudAppService<
            Advertiser, //The Book entity
            AdvertiserDto, //Used to show books
            Guid, //Primary key of the book entity
            PagedAndSortedResultRequestDto, //Used for paging/sorting
            CreateUpdateAdvertiserDto>, //Used to create/update a book
        IAdvertiserAppService //implement the IBookAppService
    {
        public AdvertiserAppService(IRepository<Advertiser, Guid> repository) : base(repository)
        {
        }
    }
}
