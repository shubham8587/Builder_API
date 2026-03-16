using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TableAPI.Interface;
using TableAPI.Models;

namespace TableAPI.Controllers
{
    [ApiController]
    [Route("api/form")]
    public class FormController : ControllerBase
    {
        private readonly IFormBAL _bal;
        private readonly ILogger<FormController> _logger;

        public FormController(
            IFormBAL bal,
            ILogger<FormController> logger)
        {
            _bal = bal;
            _logger = logger;
        }

        // ================= CREATE FORM =================
        [HttpPost("create")]
        public async Task<IActionResult> CreateForm(
            [FromBody] FormModel model)
        {
            try
            {
                _logger.LogInformation(
                    "CreateForm API called. FormName: {FormName}",
                    model?.FormName);

                var formId = await _bal.CreateForm(model);

                _logger.LogInformation(
                    "Form created successfully with Id: {FormId}",
                    formId);

                return Ok(new
                {
                    success = true,
                    formId = formId
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error occurred while creating form");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal Server Error"
                });
            }
        }

        // ================= SAVE FORM LAYOUT =================
        [HttpGet("{formId}")]
        public async Task<IActionResult> GetForm(int formId)
        {
            try
            {
                var result = await _bal.GetFormById(formId);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Form not found"
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error fetching public form {FormId}", formId);

                return StatusCode(500, new
                {
                    success = false
                });
            }
        }
        [HttpPost("save-layout")]
        public async Task<IActionResult> SaveLayout(
            [FromBody] FormLayoutRequest request)
        {
            try
            {
                if (request == null || request.FormId <= 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid form request"
                    });
                }

                if (request.Sections == null || !request.Sections.Any())
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Form layout is empty"
                    });
                }

                _logger.LogInformation(
                    "Saving layout for FormId: {FormId}",
                    request.FormId);

                await _bal.SaveFormLayout(request);

                return Ok(new
                {
                    success = true,
                    message = "Layout Saved Successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error saving layout for FormId: {FormId}",
                    request?.FormId);

                return StatusCode(500, new
                {
                    success = false,
                    message = "Internal Server Error"
                });
            }
        }

    }
}