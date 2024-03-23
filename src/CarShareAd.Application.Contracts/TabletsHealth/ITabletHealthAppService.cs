using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CarShareAd.TabletsHealth
{
    public interface ITabletHealthAppService
    {
        Task Create(TabletsHealthCreateDto input);
    }
}
