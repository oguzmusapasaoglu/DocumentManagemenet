using DocumentManagemenet.Core.Common.Helper;
using DocumentManagemenet.Core.Security.Attributes;
using DocumentManagemenet.UserDomain.Application.Services.Abractions;
using DocumentManagemenet.UserDomain.Libraries.Models;

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace DocumentManagemenet.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class UsersController : ControllerBase
{
    #region Ctor
    private readonly IUsersService _usersService;
    public UsersController(IUsersService usersService)
    {
        _usersService = usersService;
    }
    #endregion

    [HttpPost("create")]
    [AdminOnly]
    public async Task<IActionResult> Create(
        [FromBody] UsersCreateOrUpdateModel model, CancellationToken cancellationToken)
    {
        var result = await _usersService.CreateOrUpdate(model, cancellationToken);
        if (result.status != ResultEnum.Success)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpPatch("{id}")]
    [AdminOnly]
    public async Task<IActionResult> UpdateWithPatch(string id, CancellationToken cancellationToken, [FromBody] JsonPatchDocument<UsersModel> request)
    {
        var response = await _usersService.UpdateWithPatch(id, cancellationToken, request);
        return response.status == ResultEnum.Success ? Ok(response) : BadRequest(response);
    }

    [HttpGet("filter")]
    [AdminOnly]
    public async Task<IActionResult> GetDataByFilter(UsersFilterModel request)
    {
        var response = await _usersService.GetDataByFilter(request);
        return response.status == ResultEnum.Success ? Ok(response) : BadRequest(response);
    }

    [HttpGet("single")]
    [AdminOnly]
    public async Task<IActionResult> GetSingleDataByFilter(UsersFilterModel request)
    {
        var response = await _usersService.GetSingleDataByFilter(request);
        return response.status == ResultEnum.Success ? Ok(response) : BadRequest(response);
    }

    [HttpGet("{id}")]
    [AdminOnly]
    public async Task<IActionResult> GetSingleDataById(string id)
    {
        var response = await _usersService.GetSingleDataById(id);
        return response.status == ResultEnum.Success ? Ok(response) : BadRequest(response);
    }
}