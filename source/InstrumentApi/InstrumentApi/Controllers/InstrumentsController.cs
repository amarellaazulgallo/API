using Microsoft.AspNetCore.Mvc;

namespace InstrumentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstrumentsController : ControllerBase
    {
        private static List<string> instruments = new() { "Guitarra", "Batería", "Piano" };

        // <summary> GET: api/instruments </summary>
        [HttpGet]
        public ActionResult<List<string>> GetAll()
        {
            return instruments;
        }

        //  <summary> POST: api/instruments </summary>
        [HttpPost]
        public ActionResult<string> Add([FromBody] string instrument)
        {
            instruments.Add(instrument);
            return $"Instrumento agregado: {instrument}";
        }

        // <summary> PUT: api/instruments/{index} </summary>
        [HttpPut("{index}")]
        public ActionResult<string> Update(int index, [FromBody] string newName)
        {
            if (index < 0 || index >= instruments.Count)
                return NotFound("Índice no válido.");

            instruments[index] = newName;
            return $"Instrumento en posición {index} actualizado a: {newName}";
        }

        //<summary> DELETE: api/instruments/{index} </summary>
        [HttpDelete("{index}")]
        public ActionResult<string> Delete(int index)
        {
            if (index < 0 || index >= instruments.Count)
                return NotFound("Índice no válido.");

            var deleted = instruments[index];
            instruments.RemoveAt(index);
            return $"Instrumento eliminado: {deleted}";
        }
    }
}

// <summary>
// Ejemplo de comentario summary
// </summary>