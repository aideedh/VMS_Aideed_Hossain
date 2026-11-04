
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMS_Aideed_Hossain.Models;
using VMS_Aideed_Hossain.Data;

public class VehicleController : Controller
{
    private readonly AppDbContext _context;

    public VehicleController(AppDbContext context)
    {
        _context = context;
    }

    // GET: VEHICLES
    public async Task<IActionResult> Index()
    {
        return View(await _context.Vehicles.ToListAsync());
    }

    // GET: VEHICLES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(m => m.VehicleId == id);
        if (vehicle == null)
        {
            return NotFound();
        }

        return View(vehicle);
    }

    // GET: VEHICLES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: VEHICLES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("VehicleId,Make,Type,PurchaseDate,Year,Price")] Vehicle vehicle)
    {
        if (ModelState.IsValid)
        {
            _context.Add(vehicle);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(vehicle);
    }

    // GET: VEHICLES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null)
        {
            return NotFound();
        }
        return View(vehicle);
    }

    // POST: VEHICLES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("VehicleId,Make,Type,PurchaseDate,Year,Price")] Vehicle vehicle)
    {
        if (id != vehicle.VehicleId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(vehicle);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VehicleExists(vehicle.VehicleId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(vehicle);
    }

    // GET: VEHICLES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(m => m.VehicleId == id);
        if (vehicle == null)
        {
            return NotFound();
        }

        return View(vehicle);
    }

    // POST: VEHICLES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle != null)
        {
            _context.Vehicles.Remove(vehicle);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


    // LINQ 


    // GET: VEHICLES/FilterType
    public async Task<IActionResult> FilterType(VehicleType? type)
    {
        var vehicles = _context.Vehicles.AsQueryable();

        if (type.HasValue)
        {
            vehicles = vehicles.Where(v => v.Type == type.Value);
        }

        ViewBag.SelectedType = type;

        return View(await vehicles.ToListAsync());
    }

    // GET: VEHICLES/PriceSearch
    public async Task<IActionResult> PriceSearch(decimal? price)
    {
        var vehicles = _context.Vehicles.AsQueryable();

        if (price.HasValue)
        {
            vehicles = vehicles
                .Where(v => v.Price > price.Value)
                .OrderByDescending(v => v.Price);
        }
        else
        {
            vehicles = vehicles.OrderByDescending(v => v.Price);
        }

        ViewBag.SearchPrice = price;

        return View(await vehicles.ToListAsync());
    }


    private bool VehicleExists(int? vehicleid)
    {
        return _context.Vehicles.Any(e => e.VehicleId == vehicleid);
    }
}
