using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarShareAd.Repositories
{
	public interface ICarShareAdDapperRepository
	{
		Task<T?> ExecuteStoredProcedureAsync<T>(string storedProcedureName, object? parameters = null);
	}
}
