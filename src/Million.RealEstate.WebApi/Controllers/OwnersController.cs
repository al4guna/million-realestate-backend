using Microsoft.AspNetCore.Mvc;
using Million.RealEstate.Application.Interfaces;
using Million.RealEstate.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Million.RealEstate.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OwnersController : ControllerBase
    {
        private readonly IOwnerRepository _ownerRepository;

        public OwnersController(IOwnerRepository ownerRepository)
        {
            _ownerRepository = ownerRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Owner>>> GetAll()
        {
            var owners = await _ownerRepository.GetAllAsync();
            return Ok(owners);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Owner>> GetById(Guid id)
        {
            var owner = await _ownerRepository.GetByIdAsync(id);
            if (owner == null) return NotFound();
            return Ok(owner);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Owner owner)
        {
            if (owner == null) return BadRequest();
            owner.IdOwner = Guid.NewGuid();
            await _ownerRepository.AddAsync(owner);
            return CreatedAtAction(nameof(GetById), new { id = owner.IdOwner }, owner);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] Owner owner)
        {
            if (owner == null || id != owner.IdOwner) return BadRequest();
            var existing = await _ownerRepository.GetByIdAsync(id);
            if (existing == null) return NotFound();
            await _ownerRepository.UpdateAsync(owner);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var existing = await _ownerRepository.GetByIdAsync(id);
            if (existing == null) return NotFound();
            await _ownerRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
