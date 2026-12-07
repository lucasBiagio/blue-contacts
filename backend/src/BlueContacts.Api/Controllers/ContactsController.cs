using System.IdentityModel.Tokens.Jwt;
using BlueContacts.Application.Contacts;
using BlueContacts.Application.Contacts.Commands;
using BlueContacts.Application.Contacts.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlueContacts.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/contacts")]
public sealed class ContactsController(IContactService contactService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ContactDto>>> GetPage([FromQuery] ContactListQuery query, CancellationToken cancellationToken)
    {
        if (!TryGetOwnerId(out var ownerId)) return Unauthorized();
        return Ok(await contactService.GetPageAsync(ownerId, query, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ContactDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetOwnerId(out var ownerId)) return Unauthorized();
        var contact = await contactService.GetByIdAsync(ownerId, id, cancellationToken);
        return contact is null ? NotFound() : Ok(contact);
    }

    [HttpPost]
    public async Task<ActionResult<ContactDto>> Create(CreateContactCommand command, CancellationToken cancellationToken)
    {
        if (!TryGetOwnerId(out var ownerId)) return Unauthorized();
        var contact = await contactService.CreateAsync(ownerId, command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = contact.Id }, contact);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ContactDto>> Update(Guid id, UpdateContactCommand command, CancellationToken cancellationToken)
    {
        if (!TryGetOwnerId(out var ownerId)) return Unauthorized();
        var contact = await contactService.UpdateAsync(ownerId, id, command, cancellationToken);
        return contact is null ? NotFound() : Ok(contact);
    }

    [HttpPatch("{id:guid}/favorite")]
    public async Task<ActionResult<ContactDto>> SetFavorite(Guid id, SetFavoriteCommand command, CancellationToken cancellationToken)
    {
        if (!TryGetOwnerId(out var ownerId)) return Unauthorized();
        var contact = await contactService.SetFavoriteAsync(ownerId, id, command, cancellationToken);
        return contact is null ? NotFound() : Ok(contact);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetOwnerId(out var ownerId)) return Unauthorized();
        return await contactService.DeleteAsync(ownerId, id, cancellationToken) ? NoContent() : NotFound();
    }

    private bool TryGetOwnerId(out Guid ownerId) => Guid.TryParse(User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out ownerId);
}
