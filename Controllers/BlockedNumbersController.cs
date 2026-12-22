using Microsoft.AspNetCore.Mvc;
using TeamsBlockManager.Models;
using TeamsBlockManager.Services;

[ApiController]
[Route("api/[controller]")]
public class BlockedNumbersController
    : ControllerBase
{
    private readonly PowerShellService _ps;
    private readonly BlocklistService _blocklist;
    private readonly IWebHostEnvironment _environment;

    public BlockedNumbersController(
        PowerShellService ps,
        BlocklistService blocklist,
        IWebHostEnvironment environment)
    {
        _ps = ps;
        _blocklist = blocklist;
        _environment = environment;
    }
    private string GetScriptPath(
    string scriptName)
    {
        return Path.Combine(
            _environment.ContentRootPath,
            "Scripts",
            scriptName);
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] bool refresh = false)
    {
        return Ok(
            await _blocklist.Get(refresh));
    }

    [HttpPost]
    public async Task<IActionResult> Add(
        [FromBody] AddBlockedNumberRequest request)
    {
        string? number =
            PhoneNumber.Normalise(request.Number);

        if (number is null)
        {
            return BadRequest(
                "Enter a UK number starting with 0, or an " +
                "international number such as +441234567890.");
        }

        string identity =
            number.TrimStart('+');

        string pattern =
            $"^\\{number}$";

        var existing =
            await _blocklist.Get();

        var blockedBy =
            existing.FirstOrDefault(
                e => e.Enabled && e.Matches(number));

        if (blockedBy is not null)
        {
            return Conflict(
                $"{number} is already blocked by the entry " +
                $"\"{blockedBy.Identity}\".");
        }

        if (existing.Any(
            e => string.Equals(
                e.Identity,
                identity,
                StringComparison.OrdinalIgnoreCase)))
        {
            return Conflict(
                $"An entry named \"{identity}\" already exists but " +
                $"is not blocking {number}. Delete it, then add " +
                "the number again.");
        }

        try
        {
            var result =
                await _ps.RunScript(
                    GetScriptPath(
                        "AddBlockedNumber.ps1"),
                    ("Identity", identity),
                    ("Pattern", pattern),
                    ("Description", request.Description));

            return Ok(result);
        }
        finally
        {
            // Even a failed or timed-out script may have made the change.
            _blocklist.Invalidate();
        }
    }

    [HttpDelete("{identity}")]
    public async Task<IActionResult> Delete(
    string identity)
    {
        try
        {
            var result =
                await _ps.RunScript(
                    GetScriptPath(
                        "RemoveBlockedNumber.ps1"),
                    ("Identity", identity));

            return Ok(result);
        }
        finally
        {
            _blocklist.Invalidate();
        }
    }
}