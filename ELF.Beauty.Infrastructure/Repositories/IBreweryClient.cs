using ELF.Beauty.Data.Models;

namespace ELF.Beauty.Infrastructure.Repositories
{
    public interface IBreweryClient
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="perPage"></param>
        /// <returns></returns>
        Task<IEnumerable<Brewery>> GetOpenBreweriesAsync(int perPage);
    }
}
