using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TeamsBlockManager.Models;
using TeamsBlockManager.Services;

namespace TeamsBlockManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;
    private readonly PowerShellService _ps;
    private readonly BlocklistService _blocklist;

    public SettingsController(
        IWebHostEnvironment environment,
        PowerShellService ps,
        BlocklistService blocklist)
    {
        _environment = environment;
        _ps = ps;
        _blocklist = blocklist;
    }

    private string ConfigFile()
    {
        return Path.Combine(
            _environment.ContentRootPath,
            "Settings",
            "teamsauth.json");
    }

    private string ScriptPath(
        string scriptName)
    {
        return Path.Combine(
            _environment.ContentRootPath,
            "Scripts",
            scriptName);
    }

    [HttpGet]
    public IActionResult Get()
    {
        try
        {
            string json =
                System.IO.File.ReadAllText(
                    ConfigFile());

            var settings =
                JsonSerializer.Deserialize<
                    TeamsAuthSettings>(
                        json);

            return Ok(settings);
        }
        catch (Exception ex)
        {
            return BadRequest(
                new
                {
                    Error =
                        ex.Message
                });
        }
    }

    [HttpPost]
    public IActionResult Save(
        [FromBody]
        TeamsAuthSettings settings)
    {
        try
        {
            string json =
                JsonSerializer.Serialize(
                    settings,
                    new JsonSerializerOptions
                    {
                        WriteIndented =
                            true
                    });

            System.IO.File.WriteAllText(
                ConfigFile(),
                json);

            // The new settings may point to a different tenant.
            _blocklist.Invalidate();

            return Ok(
                new
                {
                    Success = true
                });
        }
        catch (Exception ex)
        {
            return BadRequest(
                new
                {
                    Error =
                        ex.Message
                });
        }
    }

    [HttpPost("test")]
    public async Task<IActionResult> Test()
    {
        try
        {
            string result =
                await _ps.RunScript(
                    ScriptPath(
                        "TestConnection.ps1"));

            return Ok(
                new
                {
                    Success = true,
                    Result =
                        result
                });
        }
        catch (Exception ex)
        {
            return BadRequest(
                new
                {
                    Success = false,
                    Error =
                        ex.Message
                });
        }
    }
}
