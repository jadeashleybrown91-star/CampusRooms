using Microsoft.AspNetCore.Mvc.Rendering;
using CampusRooms.Data;
using CampusRooms.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusRooms.Controllers
{
    public class RoomsController : Controller
    {
        private readonly AppDbContext _db;

        public RoomsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("rooms")]
        public IActionResult Index()
        {
            ViewData["Title"] = "Rooms";
            List<Room> rooms = _db.Rooms.Include(room => room.Building).OrderBy(Room => Room.Code).ToList();
            ViewBag.Count = rooms.Count;
            return View(rooms);
        }

        public void LoadBuildings(int? selectedId=null)
        {
            ViewBag.Buildings = new SelectList(_db.Buildings.OrderBy(b => b.Name), "Id", "Name", selectedId);
        }

        [HttpGet("rooms/{id:int}")]
        public IActionResult Details(int id)
        {
            Room? room = _db.Rooms.Include(room => room.Building).FirstOrDefault(room => room.Id == id);
            if (room == null)
            {
                return NotFound();
            }
            ViewData["Title"] = room.Code;
            return View(room);
        }

        [HttpGet("rooms/add")]
        public IActionResult Add()
        {
            ViewData["Title"] = "Add a room";
            LoadBuildings();
            return View(new Room());
        }

        [HttpPost("rooms/add")]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Room new_room)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Add a room";
                LoadBuildings(new_room.BuildingId);
                return View(new_room);
            }

            _db.Rooms.Add(new_room);
            try
            {
                _db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("Code", "Another room already has that code");
                ViewData["Title"] = "Add a room";
                return View(new_room);
            }

            TempData["Message"] = $"{new_room.Code} {new_room.Name} was added";
            return RedirectToAction("Index");
        }

        [HttpGet("rooms/edit/{id:int}")]
        public IActionResult Edit(int id)
        {
            Room? room = _db.Rooms.Find(id);
            if (room == null)
            {
                return NotFound();
            }
            ViewData["Title"] = "Edit a room";
            LoadBuildings(room.BuildingId);
            return View(room);
        }

        [HttpPost("rooms/edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Room changed_room)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Edit a room";
                LoadBuildings(changed_room.BuildingId);
                return View(changed_room);
            }

            Room? room = _db.Rooms.Find(id);
            if (room == null)
            {
                TempData["Message"] = "That room was deleted before you saved";
                return RedirectToAction("Index");
            }
            room.Code = changed_room.Code;
            room.Name = changed_room.Name;
            room.Seats = changed_room.Seats;
            room.HasProjector = changed_room.HasProjector;

            try
            {
                _db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("Code", "Another room already has that code");
                ViewData["Title"] = "Edit a room";
                return View(changed_room);
            }

            TempData["Message"] = $"Saved {room.Code}";
            return RedirectToAction("Index");
        }

        [HttpGet("rooms/delete/{id:int}")]
        public IActionResult Delete(int id)
        {
            Room? room = _db.Rooms.Find(id);
            if (room == null)
            {
                return NotFound();
            }
            ViewData["Title"] = "Delete a room";
            return View(room);
        }

        [HttpPost("rooms/delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            Room? room = _db.Rooms.Find(id);
            if (room == null)
            {
                TempData["Message"] = "That room was already deleted";
                return RedirectToAction("Index");
            }
            _db.Rooms.Remove(room);
            _db.SaveChanges();
            TempData["Message"] = $"{room.Code} {room.Name} was deleted";
            return RedirectToAction("Index");
        }
        [HttpGet("rooms/seats/{min:int}")]
        public IActionResult Seats(int min)
        {
            var rooms = _db.Rooms
                .FromSqlRaw("SELECT Id, Code, Name, Seats, BuildingId FROM Rooms WHERE Seats >= {0} ORDER BY Seats DESC", min)
                .Include(r => r.Building)
                .ToList();

            return View(rooms);
        }
    }
}
