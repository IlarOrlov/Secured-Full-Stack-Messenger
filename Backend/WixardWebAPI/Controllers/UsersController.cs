using AutoMapper;
using DataAccess.UnitOfWork;
using DomainModels.DTOs.User;
using Microsoft.AspNetCore.Mvc;

namespace WixardWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public UsersController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        // Example of a GET endpoint
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUser(int id)
        {
            var user = await unitOfWork.Users.GetAsync(id);
            if (user == null) return NotFound();

            var userDto = mapper.Map<UserDto>(user);
            return Ok(userDto);
        }
    }
}