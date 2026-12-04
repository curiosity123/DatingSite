using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using DatingSite_API.Data;
using DatingSite_API.Dtos;
using DatingSite_API.Helpers;
using DatingSite_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace DatingSite_API.Controllers
{
    [ServiceFilter(typeof(LogUserActivity))]
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        public IUserRepository _repo { get; }
        public UsersController(IUserRepository repo)
        {
            _repo = repo;

        }


        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery]UserParams userParams)
        {

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var currentUser = await _repo.GetUser(userId);
            userParams.UserId = userId;


            var users = await _repo.GetUsers(userParams);
            var usersToReturn = users.Select(user => user.ToListDto());

            Response.AddPagination(users.CurrentPage, users.PageSize, users.TotalCount, users.TotalPages);

            return Ok(usersToReturn);

        }
        [HttpGet("{id}", Name = "GetUser")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _repo.GetUser(id);
            var userToReturn = user.ToDetailsDto();
            return Ok(userToReturn);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UserForUpdateDto userForUpdateDto)
        {
            if (id != int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value))
                return Unauthorized();

            var userFromRepo = await _repo.GetUser(id);
            userForUpdateDto.ApplyTo(userFromRepo);
            if (await _repo.SaveAll())
                return NoContent();


            throw new System.Exception("update failed");

        }


        [HttpPost("{id}/like/{likedUserId}")]
        public async Task<IActionResult> LikeUser(int id, int likedUserId)
        {
            if (id != int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value))
                return Unauthorized();

            Like likeFromRepo = await _repo.GetLike(id, likedUserId);

            if (likeFromRepo != null)
                return BadRequest("already liked");

            var likedUser = await _repo.GetUser(likedUserId);

            if (likedUser == null)
                return NotFound();

            var like = new Like()
            {
                UserLikesId = id,
                UserIsLikedId = likedUserId
            };
            _repo.Add<Like>(like);

            if (await _repo.SaveAll())
                return Ok();

            return BadRequest("save like error");

        }

    }
}