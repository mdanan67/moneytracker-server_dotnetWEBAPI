
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using pocker_server.Dtos;
using pocker_server.model;
using pocker_server.Reposotory.Interfaces;

namespace pocker_server.controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IUser _UserReposotory;
        private readonly IMapper _mapper;
        public UserController(AppDbContext context, IMapper mapper, IUser UserReposotory)
        {
            _context = context;
            _mapper = mapper;
            _UserReposotory = UserReposotory;
        }

        [HttpPost("registration")]
        public async Task<ActionResult> Registration([FromBody] userDto user)
        {


            return StatusCode(201, "you registation successfuly");
        }

        [HttpPost]
        [Route("NewUserRegistation")]
        public async Task<ActionResult> NewUserRegistation([FromBody] userDto userdto)
        {

            var user = _mapper.Map<User>(userdto);

            await _context.User.AddAsync(user);
            await _context.SaveChangesAsync();

            return Ok(user);
        }

        [HttpGet]
        [Route("getAllUser")]
        public async Task<ActionResult> GetAlluser()
        {
            var user = _UserReposotory.getAllusers();
            return Ok(user);
        }
    }
}