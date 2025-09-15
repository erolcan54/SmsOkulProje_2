using Business.Abstract.Services;
using Entity.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Authorize(Roles ="Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class BehaviourTypeController : ControllerBase
    {
        private readonly IBehaviourTypeService _service;

        public BehaviourTypeController(IBehaviourTypeService service)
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
        public async Task<IActionResult> Add([FromBody] BehaviourType entity)
        {
            var result = await _service.AddAsync(entity);
            if (result.Success)
                return Ok(result.Message);
            return BadRequest(result.Message);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> GetList()
        {
            var result = await _service.GetListAsync();
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Delete([FromBody]  int id)
        {
            var result = await _service.DeleteAsync(id);
            if (result.Success)
                return Ok(result.Message);
            return BadRequest(result.Message);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Update([FromBody] BehaviourType entity)
        {
            var result = await _service.UpdateAsync(entity);
            if (result.Success)
                return Ok(result);
            return BadRequest(result.Message);
        }
    }
}
