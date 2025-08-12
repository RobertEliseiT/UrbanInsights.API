using Microsoft.AspNetCore.Mvc;
using UrbanInsights.API.DTOs;
using UrbanInsights.API.Interfaces;

namespace UrbanInsights.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CitiesController : ControllerBase
    {
        private readonly ICityService _cityService;

        public CitiesController(ICityService cityService)
        {
            _cityService = cityService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(CityDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CityDto>> CreateCity([FromBody] CreateCityDto createCityDto)
        {
            var cityDto = await _cityService.CreateCityAsync(createCityDto);
            return CreatedAtAction(nameof(GetCityById), new { id = cityDto.Id }, cityDto);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(CityDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CityDto>> GetCityById(int id)
        {
            var city = await _cityService.GetCityByIdAsync(id);
            return city == null ? NotFound() : Ok(city);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateCity(int id, [FromBody] UpdateCityDto updateDto)
        {
            var success = await _cityService.UpdateCityAsync(id, updateDto);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCity(int id)
        {
            var success = await _cityService.DeleteCityAsync(id);
            return success ? NoContent() : NotFound();
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(List<CitySearchResultDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<CitySearchResultDto>>> SearchCities([FromQuery] string cityName)
        {
            if (string.IsNullOrWhiteSpace(cityName))
                return BadRequest("City name is required");

            var results = await _cityService.SearchCitiesAsync(cityName);
            return Ok(results);
        }
    }
}