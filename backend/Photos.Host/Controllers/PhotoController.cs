using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Photos.App.Services;
using Photos.App.Models;
using Microsoft.AspNetCore.Authorization;
namespace MyApp.Namespace
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PhotoController(IPhotoService photoService) : ControllerBase
    {
        [HttpPost]
        [RequestSizeLimit(2_097_152)]
        public async Task<IActionResult> UploadPhoto(IFormFile photo)
        {
            await photoService.Upload(photo);
            return Ok();
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<PhotoModel>))]
        public async Task<IActionResult> GetAllPhotos()
        {
            var photos = await photoService.GetAllPhotos();
            return Ok(photos);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PhotoModel))]
        public async Task<IActionResult> GetPhotoById(Guid id)
        {
            var photo = await photoService.GetPhotoById(id);
            if (photo is null)
            {
                return NotFound();
            }
            return Ok(photo);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePhotoById(Guid id)
        {
            var success = await photoService.DeletePhoto(id);
            if (!success)
            {
                NotFound();
            }
            return Ok();
        }


        [HttpGet("blob/{id}")]
        [ResponseCache(Location = ResponseCacheLocation.Client, Duration = 3600)]
        public async Task<IActionResult> GetPhotoBlobById([FromRoute] Guid id)
        {
            var blob = await photoService.GetBlob(id);
            if (blob is null)
            {
                return NotFound();
            }

            return File(blob.Data, blob.Type);

        }
    }
}
