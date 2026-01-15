using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using pet_supplies_eStore.Application.Contracts.IServices;
using pet_supplies_eStore.Application.Models.Brand;
using System.Net.Mime;

namespace pet_supplies_eStore.API.Controllers
{
    /// <summary>
    /// Manages brand resources including listing, retrieving, creating,
    /// updating and soft-deleting brands.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces(MediaTypeNames.Application.Json)]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandService _brandService;
        private readonly IWebHostEnvironment _env;

        public BrandsController(IBrandService brandService, IWebHostEnvironment env)
        {
            _brandService = brandService;
            _env = env;
        }

        /// <summary>
        /// Gets all active brands.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>List of active brands.</returns>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IReadOnlyList<BrandDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> List(CancellationToken ct = default)
        {
            var items = await _brandService.GetAllActiveAsync(ct);
            return Ok(items);
        }

        /// <summary>
        /// Gets a single brand by its unique identifier.
        /// </summary>
        /// <param name="id">Brand identifier.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The requested brand or 404 if not found.</returns>
        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(BrandDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BrandDto>> Get(Guid id, CancellationToken ct = default)
        {
            var dto = await _brandService.GetByIdAsync(id, ct);
            if (dto is null) return NotFound();
            return Ok(dto);
        }

        /// <summary>
        /// Creates a new brand with optional logo image upload.
        /// </summary>
        /// <param name="form">Brand data and image file sent as form-data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The created brand.</returns>
        [HttpPost]
        // [Authorize]
        [ProducesResponseType(typeof(BrandDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BrandDto>> Create(
            [FromForm] BrandCreateForm form,
            CancellationToken ct = default)
        {
            // 1) Save image (if any) and get relative path
            string? relativeImagePath = null;

            if (form.Image is not null && form.Image.Length > 0)
            {
                var uploadsRoot = Path.Combine(_env.WebRootPath, "images", "brands");
                Directory.CreateDirectory(uploadsRoot);

                var ext = Path.GetExtension(form.Image.FileName);
                var fileName = $"{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(uploadsRoot, fileName);

                using var stream = System.IO.File.Create(filePath);
                await form.Image.CopyToAsync(stream, ct);

                relativeImagePath = $"images/brands/{fileName}";
            }

            var appRequest = new BrandCreateRequest
            {
                Name = form.Name,
                Country = form.Country,
                Website = form.Website,
                ImageUrl = relativeImagePath
            };

            var dto = await _brandService.CreateAsync(appRequest, ct);

            return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        }

        /// <summary>
        /// Updates an existing brand.
        /// </summary>
        /// <param name="id">Brand identifier.</param>
        /// <param name="request">Updated brand data.</param>
        /// <param name="ct">Cancellation token.</param>
        [HttpPut("{id:guid}")]
        // [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] BrandUpdateRequest request,
            CancellationToken ct = default)
        {
            if (request is null)
                return ValidationProblem("Request body is required.");

            if (string.IsNullOrWhiteSpace(request.Name))
                return ValidationProblem("Name is required.");

            try
            {
                await _brandService.UpdateAsync(id, request, ct);
                return NoContent();
            }
            catch (InvalidOperationException ex)
                when (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Problem(
                    title: "Conflict",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status409Conflict);
            }
        }

        /// <summary>
        /// Soft-deletes a brand by marking it as deleted.
        /// </summary>
        /// <param name="id">Brand identifier.</param>
        /// <param name="ct">Cancellation token.</param>
        [HttpDelete("{id:guid}")]
        // [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
        {
            try
            {
                await _brandService.SoftDeleteAsync(id, null, ct);
                return NoContent();
            }
            catch (InvalidOperationException ex)
                when (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Returns a standardized 400 validation error.
        /// </summary>
        private ActionResult ValidationProblem(string message) =>
            Problem(
                title: "Validation error",
                detail: message,
                statusCode: StatusCodes.Status400BadRequest);
    }
}

