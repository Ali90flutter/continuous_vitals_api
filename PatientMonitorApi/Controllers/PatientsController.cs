using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PatientMonitorApi.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace PatientMonitorApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public PatientsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("vitals")]
        public async Task<IActionResult> GetPatientVitals(int locCode = 10, int topCount = 100)
        {
            var result = new List<PatientVitalDto>();

            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("sp_GetPatientVitalsByLocation", conn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@LocCode", locCode);
            cmd.Parameters.AddWithValue("@TopCount", topCount);

            await conn.OpenAsync();
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(new PatientVitalDto
                {
                    MrNo = reader["MrNo"]?.ToString() ?? "",
                    MrName = reader["mr_name"]?.ToString() ?? "",
                    VisitNo = reader["VisitNo"] != DBNull.Value ? Convert.ToInt32(reader["VisitNo"]) : 0,
                    HRate = reader["HRate"] != DBNull.Value ? Convert.ToInt32(reader["HRate"]) : null,
                    Saturation = reader["Saturation"] != DBNull.Value ? Convert.ToDecimal(reader["Saturation"]) : null,
                    BloodPressure = reader["BloodPressure"]?.ToString() ?? "",
                    Priority = reader["Priority"]?.ToString() ?? "",
                    Status = reader["Status"] != DBNull.Value ? Convert.ToInt32(reader["Status"]) : 0
                });
            }

            return Ok(result);
        }
    }
}
