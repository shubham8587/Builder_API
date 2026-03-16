using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Data;
using TableAPI.BAL;
using TableAPI.Models;

namespace TableAPI.Controllers
{
    [ApiController]
    [Route("api/dbdesigner")]
    public class DbDesignerController : ControllerBase
    {
        private readonly DbDesignerBAL _bal;
        private readonly ILogger<DbDesignerController> _logger;

        public DbDesignerController(
            DbDesignerBAL bal,
            ILogger<DbDesignerController> logger)
        {
            _bal = bal;
            _logger = logger;
        }

        // =====================================
        // GET TABLES
        // =====================================
        [HttpGet("tables")]
        public IActionResult Tables()
        {
            try
            {
                var dt = _bal.GetTables();

                // ✅ Convert DataTable → List
                var tables = dt.AsEnumerable()
                    .Select(r => new
                    {
                        table_name = r["table_name"].ToString()
                    })
                    .ToList();

                return Ok(new
                {
                    success = true,
                    data = tables
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet("columns/{table}")]
        public IActionResult Columns(string table)
        {
            try
            {
                var dt = _bal.GetColumns(table);

                var columns = dt.AsEnumerable()
                    .Select(r => new
                    {
                        column_name = r["column_name"].ToString(),
                        data_type = r["data_type"].ToString()
                    })
                    .ToList();

                return Ok(new
                {
                    success = true,
                    data = columns
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // =====================================
        // CREATE FUNCTION
        // =====================================
        [HttpPost("create-function")]
        public IActionResult CreateFunction(
            [FromBody] FunctionBuilderRequest req)
        {
            try
            {
                if (req == null)
                    return BadRequest(new
                    {
                        success = false,
                        message = "Invalid request"
                    });

                var result =
                    _bal.CreateFunction(req);

                return Ok(new
                {
                    success = result,
                    message = "Function created successfully"
                });
            }
            catch (PostgresException pgEx)
            {
                // PostgreSQL error
                _logger.LogError(pgEx,
                    "Postgres Error");

                return BadRequest(new
                {
                    success = false,
                    message = pgEx.MessageText
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Function creation failed");

                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}