using CampusRooms.Data;
using CampusRooms.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusRooms.Controllers;

public class BuildingsController : Controller
{
    private readonly AppDbContext _db;

    public BuildingsController(AppDbContext db)
    {
        _db = db;
    }
    public IActionResult Index()
    {
        var buildings = _db.Buildings.ToList();
        return View(buildings);
    }
    public IActionResult Details(int id)
    {
        Building? building = _db.Buildings.Include(building => building.Rooms).FirstOrDefault(building => building.Id == id);

        if (building == null)
        {
            return NotFound();
        }

        return View(building);
    }
}

