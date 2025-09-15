using Business.Abstract.Services;
using Entity.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstitutionInUserController : ControllerBase
    {
        private IinstitutionInUserService _service;

        public InstitutionInUserController(IinstitutionInUserService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result.Success)
                return Ok(result);
            return BadRequest(result.Message);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Add([FromBody] InstitutionInUser entity)
        {
            var result = await _service.AddAsync(entity);
            if (result.Success)
                return Ok(result);
            return BadRequest(result.Message);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetList()
        {
            var result = await _service.GetListAsync();
            if (result.Success)
                return Ok(result);
            return BadRequest(result.Message);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            if (result.Success)
                return Ok(result);
            return BadRequest(result.Message);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Update([FromBody] InstitutionInUser entity)
        {
            var result = await _service.UpdateAsync(entity);
            if (result.Success)
                return Ok(result);
            return BadRequest(result.Message);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetListByInstitutionId(int institutionId)
        {
            var result = await _service.GetListByInstitutionId(institutionId);
            if (result.Success)
                return Ok(result);
            return BadRequest(result.Message);
        }
    }
}
