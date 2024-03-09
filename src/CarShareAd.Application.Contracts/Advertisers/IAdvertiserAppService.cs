using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace CarShareAd.Advertisers
{
    public interface IAdvertiserAppService : ICrudAppService< //Defines CRUD methods
            AdvertiserDto, //Used to show books
            Guid, //Primary key of the book entity
            PagedAndSortedResultRequestDto, //Used for paging/sorting
            CreateUpdateAdvertiserDto> //Used to create/update a book
    {
        Task<List<AdvertiserDto>> GetAllActiveAsync();

    }
}
