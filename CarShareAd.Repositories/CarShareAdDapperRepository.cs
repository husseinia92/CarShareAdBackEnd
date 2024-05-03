using CarShareAd.EntityFrameworkCore;
using Dapper;
using System.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories.Dapper;
using Volo.Abp.EntityFrameworkCore;

namespace CarShareAd.Repositories
{
	public class CarShareAdDapperRepository : DapperRepository<CarShareAdDbContext>, ICarShareAdDapperRepository, ITransientDependency
	{
		public CarShareAdDapperRepository(IDbContextProvider<CarShareAdDbContext> dbContextProvider)
	 : base(dbContextProvider)
		{
		}

		public async Task<T?> ExecuteStoredProcedureAsync<T>(string storedProcedureName, object? parameters = null)
		{
			var dbConnection = await GetDbConnectionAsync();
			var result = dbConnection.Query<T>(storedProcedureName, parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
			return result;
		}
	}
}
