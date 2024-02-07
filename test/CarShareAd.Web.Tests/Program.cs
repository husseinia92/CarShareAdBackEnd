using Microsoft.AspNetCore.Builder;
using CarShareAd;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
await builder.RunAbpModuleAsync<CarShareAdWebTestModule>();

public partial class Program
{
}
