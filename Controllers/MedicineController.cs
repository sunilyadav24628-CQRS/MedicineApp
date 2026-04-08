using Microsoft.AspNetCore.Mvc;
using MedicineApp.Models;
using MedicineApp.Services;

namespace MedicineApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicineController : ControllerBase
    {
        private readonly MedicineService _service = new MedicineService();

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpPost]
        public IActionResult Post([FromBody] Medicine medicine)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _service.Add(medicine);
            return Ok(new { message = "Medicine added successfully" });
        }

        [HttpPut("{index}")]
        public IActionResult Put(int index, [FromBody] Medicine medicine)
        {
            _service.Update(index, medicine);
            return Ok(new { message = "Updated successfully" });
        }

        [HttpDelete("{index}")]
        public IActionResult Delete(int index)
        {
            _service.Delete(index);
            return Ok(new { message = "Deleted successfully" });
        }
    }
}