using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WebApiCs_TaskManageService.Helpers;
using WebApiCs_TaskManageService.Model.DataTypes;

namespace WebApiCs_TaskManageService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskStatisticController(IConfiguration configuration, IHttpClientFactory httpClient) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetCountTask()
        {
            try
            {
                var client = httpClient.CreateClient();

                var data = new ApiAuthSettings()
                {
                    Id = configuration["ServiceSetting:Id"]!,
                    Secret = HashHelper.GetHashString( configuration["ServiceSetting:Secret"]!)
                };

                var responce = await client.PostAsJsonAsync(configuration["ServiceSetting:Url"]!, data);

                if (responce.IsSuccessStatusCode)
                {
                    var count = await responce.Content.ReadFromJsonAsync<int>();
                    return Ok(count);
                }
                else
                {
                    return StatusCode((int)responce.StatusCode, responce.ReasonPhrase);

                }
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

    }
}
