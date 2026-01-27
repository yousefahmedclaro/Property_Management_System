using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Claro.Application.Common.Interfaces;

[ApiController]
[Route("[controller]")]
public class TestController(ICacheService Cache) : ControllerBase
{

    [HttpGet("manual-cache-test")]
    public async Task<IActionResult> ManualCacheTest()
    {
        // 1️⃣ Add a value with expiration
        await Cache.SetData("greeting", "Hello World", DateTimeOffset.Now.AddSeconds(5));
        var beforeExpire = await Cache.GetData<string>("greeting");

        // 2️⃣ Wait for expiration
        await Task.Delay(6000);
        var afterExpire = await Cache.GetData<string>("greeting");

        // 3️⃣ Remove manually
        await Cache.RemoveData("greeting");
        var afterRemove = await Cache.GetData<string>("greeting");

        return Ok(new
        {
            BeforeExpiration = beforeExpire,
            AfterExpiration = afterExpire,
            AfterRemove = afterRemove
        });
    }
}
