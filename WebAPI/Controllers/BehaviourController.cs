using Business.Abstract.Services;
using Entity.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin, Guidance Counselor")]
    public class BehaviourController : ControllerBase
    {
        private IBehaviourService _service;

        public BehaviourController(IBehaviourService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("[action]/{id?}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Add([FromBody] Behaviour entity)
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
        [Route("[action]/{id?}")]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            var result = await _service.DeleteAsync(id);
            if (result.Success)
                return Ok(result.Message);
            return BadRequest(result.Message);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Update([FromBody] Behaviour entity)
        {
            var result = await _service.UpdateAsync(entity);
            if (result.Success)
                return Ok(result.Message);
            return BadRequest(result.Message);
        }

        [HttpGet]
        [Route("[action]/{id}")]
        public async Task<IActionResult> GetListByBehaviourTypeId(int id)
        {
            var result = await _service.GetListByBehaviourTypeIdAsync(id);
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> PositiveBehaviourCount()
        {
            var result = await _service.PositiveBehaviourCount();
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<IActionResult> NegativeBehaviourCount()
        {
            var result = await _service.NegativeBehaviourCount();
            if (result.Success)
                return Ok(result.Data);
            return BadRequest(result.Message);
        }
    }
}
