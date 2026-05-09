using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WebApplicationAPIDemo.DAL.Service;
using WebApplicationAPIDemo.Model;

namespace WebApplicationAPIDemo.Controllers
{
    [Route("api/matches")]
    [ApiController]
    public class MatchesController : ControllerBase
    {
        // Unity llama aquí al final de una run o al guardar
        [HttpPost]
        public IActionResult Save([FromBody] MatchRequest request)
        {
            var service = new MatchService();
            try
            {
                int matchId = service.SaveMatch(request);
                return Ok(new { id = matchId, message = "Partida registrada con éxito" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // Flutter llama aquí para ver el historial del usuario
        [HttpGet("history/{userId}")]
        public List<MatchRequest> GetHistory(int userId)
        {
            var service = new MatchService();
            return service.GetHistory(userId);
        }

        [HttpGet("active/{userId}")]
        public List<MatchRequest> GetActiveMatches(int userId)
        {
            var service = new MatchService();
            // Unity llamará aquí y recibirá un JSON completo con oro, cartas, fecha de guardado...
            return service.GetActiveMatches(userId);
        }
    }
}