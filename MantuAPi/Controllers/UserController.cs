using MantuAPi.DAL;
using MantuAPi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MantuAPi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _repo;

        public UserController(IUserRepository repo)
        {
            _repo = repo;
        }

        [HttpPost("Insert")]
        public IActionResult Insert(User profile)
        {
            var result = _repo.Insert(profile);
            return Ok(result);
        }
        [HttpPost("UploadPhoto")]
        public async Task<IActionResult> UploadPhoto(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            // Save in "Photos" folder inside project root
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Photos");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return relative URL (for DB storage)
            var photoUrl = $"Photos/{fileName}";

            return Ok(new { photoUrl });
        }


        [HttpPut("Update")]
        public IActionResult Update(User profile)
        {
            var result = _repo.Update(profile);
            return Ok(result);
        }

        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            var result = _repo.delete(id);
            return Ok(result);
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var result = _repo.GetAll();
            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            var result = _repo.GetById(id);
            return Ok(result);
        }
    }
}