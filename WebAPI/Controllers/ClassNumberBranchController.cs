using Business.Abstract.Services;
using Entity.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassNumberBranchController : ControllerBase
    {
        private readonly IClassNumberBranchService _service;

        public ClassNumberBranchController(IClassNumberBranchService service)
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
        public async Task<IActionResult> Add([FromBody] ClassNumberBranch entity)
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
        public async Task<IActionResult> Update([FromBody] ClassNumberBranch entity)
        {
            var result = await _service.UpdateAsync(entity);
            if (result.Success)
                return Ok(result);
            return BadRequest(result.Message);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetListByInstitutionIdAsync(int classNumberBranchId)
        {
            var result = await _service.GetByIdAsync(classNumberBranchId);
            if (result.Success)
                return Ok(result);
            return BadRequest(result.Message);
        }
    }
}
