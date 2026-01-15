using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using pet_supplies_eStore.Application.Contracts.IServices;
using pet_supplies_eStore.Application.Models.Category;
using System.Net.Mime;

namespace pet_supplies_eStore.API.Controllers
{
    /// <summary>
    /// Manages catalog categories including navigation trees and
    /// CRUD operations for category resources.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces(MediaTypeNames.Application.Json)]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        /// <summary>
        /// Gets the full hierarchical tree of categories.
        /// Useful for main navigation and filter sidebars.
        /// </summary>
        /// <param name="culture">Culture code for localized names ("en", "ka").</param>
        /// <param name="ct">Cancellation token.</param>
        [HttpGet("tree")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IReadOnlyList<CategoryTreeDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<CategoryTreeDto>>> GetTree(
            [FromQuery] string culture = "en",
            CancellationToken ct = default)
        {
            var result = await _categoryService.GetTreeAsync(culture, ct);
            return Ok(result);
        }

        /// <summary>
        /// Gets a flat list of all categories.
        /// Useful for admin dropdowns (e.g. selecting a parent category).
        /// </summary>
        /// <param name="culture">Culture code for localized names.</param>
        /// <param name="ct">Cancellation token.</param>
        [HttpGet("flat")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IReadOnlyList<CategoryDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAllFlat(
            [FromQuery] string culture = "en",
            CancellationToken ct = default)
        {
            var result = await _categoryService.GetAllFlatAsync(culture, ct);
            return Ok(result);
        }

        /// <summary>
        /// Gets a single category by its unique identifier.
        /// </summary>
        /// <param name="id">Category identifier.</param>
        /// <param name="culture">Culture code for localized names.</param>
        /// <param name="ct">Cancellation token.</param>
        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryDto>> GetById(
            Guid id,
            [FromQuery] string culture = "en",
            CancellationToken ct = default)
        {
            var result = await _categoryService.GetByIdAsync(id, culture, ct);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Gets a single category by its URL-friendly slug.
        /// </summary>
        /// <param name="slug">Category slug (e.g. "dog-food").</param>
        /// <param name="culture">Culture code for localized names.</param>
        /// <param name="ct">Cancellation token.</param>
        [HttpGet("slug/{slug}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryDto>> GetBySlug(
            string slug,
            [FromQuery] string culture = "en",
            CancellationToken ct = default)
        {
            var result = await _categoryService.GetBySlugAsync(slug, culture, ct);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Creates a new category.
        /// </summary>
        /// <param name="request">Category creation data.</param>
        /// <param name="ct">Cancellation token.</param>
        [HttpPost]
        // [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status201Created)]
        public async Task<ActionResult<CategoryDto>> Create(
            [FromBody] CategoryCreateRequest request,
            CancellationToken ct = default)
        {
            var result = await _categoryService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id, culture = "en" }, result);
        }

        /// <summary>
        /// Updates an existing category.
        /// </summary>
        /// <param name="id">Category identifier.</param>
        /// <param name="request">Updated category data.</param>
        /// <param name="ct">Cancellation token.</param>
        [HttpPut("{id:guid}")]
        // [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryDto>> Update(
            Guid id,
            [FromBody] CategoryUpdateRequest request,
            CancellationToken ct = default)
        {
            var result = await _categoryService.UpdateAsync(id, request, ct);
            return Ok(result);
        }

        /// <summary>
        /// Soft-deletes a category.
        /// </summary>
        /// <param name="id">Category identifier.</param>
        /// <param name="ct">Cancellation token.</param>
        [HttpDelete("{id:guid}")]
        // [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct = default)
        {
            await _categoryService.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
