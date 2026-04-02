using AppLogic;
using DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers
{
    [EnableCors("DemoPolicy")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentManager _appointmentManager;

        public AppointmentController(IAppointmentManager appManager)
        {
            _appointmentManager = appManager;
        }

        [HttpPost("CrearCita")]
        public ApiResponse CreateAppointment(Appointment dto)
        {
            var response = new ApiResponse();
            try
            {
                response.Data = _appointmentManager.CreateAppointment(dto);
                response.Result = "ok";
            }
            catch (Exception ex)
            {
                response.Result = "error";
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpGet("GetAppointmentByPatientId")]
        public IActionResult GetAppointmentByPatientId(int patientId)
        {
            // Leer claims del token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            // Si no es Admin Y el patientId no coincide con el del token → rechazar
            if (role != "Admin" && userIdClaim != patientId.ToString())
            {
                return Unauthorized(new ApiResponse
                {
                    Result = "error",
                    Message = "Accion no permitida, valores ingresados inconstistentes."
                });
            }

            var response = new ApiResponse();
            try
            {
                response.Data = _appointmentManager.GetAppointmentByPatientId(patientId);
                response.Result = "ok";
            }
            catch (Exception ex)
            {
                response.Result = "error";
                response.Message = ex.Message;
            }
            return Ok(response);
        }
    }
}