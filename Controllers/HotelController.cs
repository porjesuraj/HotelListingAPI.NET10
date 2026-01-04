using HotelListingAPI.NET10.Data;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HotelListingAPI.NET10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelController : ControllerBase
    {

        private List<Hotel> GetHotels()
        {
            var hotels = new List<Hotel>();

            hotels.Add(new Hotel { Id = 1, Name = "taj", Address = "mumbai", Rating = 1 });
            hotels.Add(new Hotel { Id = 2, Name = "bajaj", Address = "pune", Rating = 2 });
            hotels.Add(new Hotel { Id = 3, Name = "kash", Address = "nashik", Rating = 5 });
            hotels.Add(new Hotel { Id = 4, Name = "new taj", Address = "goa", Rating = 4 });

            return hotels;

        }

        // GET: api/<HotelsController>
        [HttpGet]
        public IEnumerable<Hotel> Get()
        {
            return GetHotels();
        }

        // GET api/<HotelsController>/5
        [HttpGet("{id}")]
        public ActionResult<Hotel> Get(int id)
        {
            var hotels = GetHotels();

          var hotel =  hotels.Where(h => h.Id == id);

            if(hotel == null)
            {
                return NotFound();
            }

            return Ok(hotel);
        }

        // POST api/<HotelsController>
        [HttpPost]
        public ActionResult<Hotel> Post([FromBody] Hotel hotel)
        {
            var hotels = GetHotels();
            if (hotels.Any(h => h.Id == hotel.Id))
            {

                return BadRequest("Hotel with id exists");
            }

            hotels.Add(hotel);

            return CreatedAtAction(nameof(Get), new { id = hotel.Id}, hotel);
        }

        // PUT api/<HotelsController>/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Hotel updatedHotel)
        {
            var hotels = GetHotels();
            var existingHotel = hotels.FirstOrDefault(h => h.Id == id);

            if (existingHotel == null)
            { return NotFound();
            }

            existingHotel.Name = updatedHotel.Name;
            existingHotel.Address = updatedHotel.Address;
            existingHotel.Rating = updatedHotel.Rating;

            return NoContent(); 


        }

        // DELETE api/<HotelsController>/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var hotels = GetHotels();
            var existingHotel = hotels.FirstOrDefault(q => q.Id == id);

            if(existingHotel == null)
            {
                return NotFound(new {message = "Hotel Not Found"});
            }

            hotels.Remove(existingHotel);

            return NoContent();
        }
    }
}
