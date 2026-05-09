using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WebApplicationAPIDemo.DAL.Service;
using WebApplicationAPIDemo.Model;

namespace WebApplicationAPIDemo.Controllers
{
    [EnableCors]
    [Route("api/abilities")] // Cambiamos la ruta principal
    [ApiController]
    public class AbilitiesController : ControllerBase
    {
        // GET: api/abilities
        // Devuelve absolutamente TODAS las habilidades de la base de datos
        [HttpGet]
        public List<AbilityModel> Get()
        {
            AbilityService objAbilityService = new AbilityService();
            return objAbilityService.GetAll();
        }

        // --- NUESTRO ENDPOINT ESTRELLA PARA UNITY ---
        // GET: api/abilities/owner/Natalia
        // Unity usará esta ruta exacta para descargar los mazos personalizados
        [HttpGet("owner/{ownerName}")]
        public List<AbilityModel> GetByOwner(string ownerName)
        {
            AbilityService objAbilityService = new AbilityService();
            return objAbilityService.GetByOwnerCharacter(ownerName);
        }

        // GET api/abilities/5
        // Devuelve una sola habilidad específica por su ID numérico
        [HttpGet("{id}")]
        public AbilityModel Get(int id)
        {
            AbilityService objAbilityService = new AbilityService();
            return objAbilityService.GetById(id);
        }

        // POST api/abilities
        // Para inyectar nuevas habilidades desde un formulario o Postman
        [HttpPost]
        public AbilityModel Post([FromBody] AbilityModel ability)
        {
            AbilityService objAbilityService = new AbilityService();
            return objAbilityService.Add(ability);
        }

        // PUT api/abilities/5
        // (Nota: Si quieres usar este endpoint, tendrás que añadir la función Update en tu AbilityService
        // similar a como hicimos el Add, haciendo un "UPDATE Abilities SET...")
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] AbilityModel ability)
        {
            AbilityService objAbilityService = new AbilityService();
            ability.Id = id; // Aseguramos que el ID del body es el de la ruta

            bool actualizado = objAbilityService.Update(ability);

            if (actualizado)
                return Ok(new { message = "Habilidad actualizada correctamente" });
            else
                return NotFound(new { message = "No se encontró la habilidad" });
        }


        // DELETE api/abilities/5
        // Para borrar una habilidad
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            AbilityService objAbilityService = new AbilityService();
            objAbilityService.Delete(id);
        }
    }
}