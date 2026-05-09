using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WebApplicationAPIDemo.DAL.Service;
using WebApplicationAPIDemo.Model;

namespace WebApplicationAPIDemo.Controllers
{
    [EnableCors]
    [Route("api/cards")]
    [ApiController]
    public class CardsController : ControllerBase
    {
        // GET: api/cards
        // Unity llama aquí para descargar toda la tienda al inicio de la partida
        [HttpGet]
        public List<CardModel> Get()
        {
            CardService objCardService = new CardService();
            return objCardService.GetAll();
        }

        // GET api/cards/5
        [HttpGet("{id}")]
        public CardModel Get(int id)
        {
            CardService objCardService = new CardService();
            return objCardService.GetById(id);
        }

        // POST api/cards
        // Para añadir nuevas cartas a la BD desde un panel de admin o Postman
        [HttpPost]
        public CardModel Post([FromBody] CardModel card)
        {
            CardService objCardService = new CardService();
            return objCardService.Add(card);
        }

        // PUT api/cards/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] CardModel card)
        {
            CardService objCardService = new CardService();
            card.Id = id;

            bool actualizado = objCardService.Update(card);

            if (actualizado)
                return Ok(new { message = "Carta actualizada correctamente" });
            else
                return NotFound(new { message = "No se encontró la carta" });
        }

        // DELETE api/cards/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            CardService objCardService = new CardService();
            objCardService.Delete(id);
        }
    }
}