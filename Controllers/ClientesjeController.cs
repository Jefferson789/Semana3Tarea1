
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Semana3Tarea1.Models;
using Semana3Tarea1.Data;

public class ClientesjeController : Controller
{
    private readonly ApplicationDbContext _context;

    public ClientesjeController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CLIENTESJES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Tclientes.ToListAsync());
    }

    // GET: CLIENTESJES/Details/5
    public async Task<IActionResult> Details(int? clienteid)
    {
        if (clienteid == null)
        {
            return NotFound();
        }

        var clientesje = await _context.Tclientes
            .FirstOrDefaultAsync(m => m.ClienteId == clienteid);
        if (clientesje == null)
        {
            return NotFound();
        }

        return View(clientesje);
    }

    // GET: CLIENTESJES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CLIENTESJES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ClienteId,Nombre,Apellido1,Apellido2,Cedula,Email,Telefono,Direccion,FechaNacimiento,Ciudad,Provincia,Pais")] Clientesje clientesje)
    {
        if (ModelState.IsValid)
        {
            _context.Add(clientesje);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(clientesje);
    }

    // GET: CLIENTESJES/Edit/5
    public async Task<IActionResult> Edit(int? clienteid)
    {
        if (clienteid == null)
        {
            return NotFound();
        }

        var clientesje = await _context.Tclientes.FindAsync(clienteid);
        if (clientesje == null)
        {
            return NotFound();
        }
        return View(clientesje);
    }

    // POST: CLIENTESJES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? clienteid, [Bind("ClienteId,Nombre,Apellido1,Apellido2,Cedula,Email,Telefono,Direccion,FechaNacimiento,Ciudad,Provincia,Pais")] Clientesje clientesje)
    {
        if (clienteid != clientesje.ClienteId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(clientesje);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClientesjeExists(clientesje.ClienteId))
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
        return View(clientesje);
    }

    // GET: CLIENTESJES/Delete/5
    public async Task<IActionResult> Delete(int? clienteid)
    {
        if (clienteid == null)
        {
            return NotFound();
        }

        var clientesje = await _context.Tclientes
            .FirstOrDefaultAsync(m => m.ClienteId == clienteid);
        if (clientesje == null)
        {
            return NotFound();
        }

        return View(clientesje);
    }

    // POST: CLIENTESJES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? clienteid)
    {
        var clientesje = await _context.Tclientes.FindAsync(clienteid);
        if (clientesje != null)
        {
            _context.Tclientes.Remove(clientesje);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ClientesjeExists(int? clienteid)
    {
        return _context.Tclientes.Any(e => e.ClienteId == clienteid);
    }
}
