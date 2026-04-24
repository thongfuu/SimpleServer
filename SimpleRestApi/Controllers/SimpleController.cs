using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleLogic;
using SimpleLogic.Models;

namespace SimpleRestApi.Controllers
{
    [Route("api/[controller]/v1")]     //      Simple/v1
    [ApiController]
    public class SimpleController : ControllerBase
    {
        [HttpGet("tables/{tableID}")]
        public Table GetTable(int tableID)
        {
            return new SimpleLogic.DomainLogic(MyConfig.ConnStr).GetTable(tableID);
        }
    }
}
