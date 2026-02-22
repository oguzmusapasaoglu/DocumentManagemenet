using DocumentManagemenet.AuthenticationDomain.Application.Services.Interfaces;
using DocumentManagemenet.Core.Common.Helper;
using DocumentManagemenet.Domains.Authentication.DomainServices.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentManagemenet.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class AuthenticationController : ControllerBase
{
    #region Ctor
    private IUserAuthenticationService _service;
    public AuthenticationController(IUserAuthenticationService service)
    {
        _service = service;
    }
    #endregion

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(UserLoginRequestModel requestModel)
    {
        var result = await _service.UserLogin(requestModel);
        if (result.status != ResultEnum.Success)
            return BadRequest(result);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken()
    {
        var result = await _service.RefreshToken();
        if (result.status != ResultEnum.Success)
            return BadRequest(result);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpGet("password-reset")]
    public async Task<IActionResult> PasswordReset(string eMail)
    {
        var servicesResponse = await _service.UserPasswordReset(eMail);
        if (servicesResponse.IsSuccess)
            return Ok(servicesResponse.Message);
        else
            return BadRequest(servicesResponse.Message);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var servicesResponse = await _service.GetLoggedUserInfo(Request);
        if (servicesResponse.status == ResultEnum.Success && servicesResponse.result.data is not null)
            return Ok(servicesResponse.result);
        else
            return BadRequest(servicesResponse.messageList.First());
    }

    [Authorize]
    [HttpGet("change-password")]
    public async Task<IActionResult> ChangePass([FromBody] UserPasswordChangeModel model)
    {
        var servicesResponse = await _service.UserPasswordChange(model);
        if (servicesResponse.IsSuccess)
            return Ok(servicesResponse.Message);
        else
            return BadRequest(servicesResponse.Message);
    }
}