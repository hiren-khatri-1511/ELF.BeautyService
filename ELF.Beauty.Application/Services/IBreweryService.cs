using ELF.Beauty.Application.Requests;
using ELF.Beauty.Application.Responses;

namespace ELF.Beauty.Application.Services
{
    public interface IBreweryService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<GetBreweriesResponse> GetBreweriesAsync(GetBreweriesRequest request);
    }
}
