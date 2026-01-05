using InvernaderoIoT.Data;
using InvernaderoIoT.DTOs;
using InvernaderoIoT.Hubs;
using InvernaderoIoT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace InvernaderoIoT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LecturasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<InvernaderoHub> _hubContext;

        public LecturasController(ApplicationDbContext context, IHubContext<InvernaderoHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        [HttpPost]
        public async Task<IActionResult> RecibirDato([FromBody] LecturaSensor lectura)
        {
            // 1. Guardar en Postgres (Histórico RF.HIS.01)
            _context.LecturasSensores.Add(lectura);
            await _context.SaveChangesAsync();

            // 2. Emitir por SignalR (Monitoreo en tiempo real)
            await _hubContext.Clients.All.SendAsync("RecibirLectura", lectura);

            return Ok(new { mensaje = "Dato procesado y transmitido", id = lectura.Id });
        }
    }
}
