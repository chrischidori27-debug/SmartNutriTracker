
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartNutriTracker.Modelos;
using System.ComponentModel.DataAnnotations;

namespace SmartNutriTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlimentosController : ControllerBase
{
    private readonly IDbContextFactory<SmartNutriTrackerContext> _contextFactory;

    public AlimentosController(
        IDbContextFactory<SmartNutriTrackerContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // GET: api/alimentos
    [HttpGet]
    public async Task<IActionResult> ListarAlimentos()
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var alimentos = await context.Alimentos
            .AsNoTracking()
            .Where(a => a.Estado == true)
            .OrderBy(a => a.Nombre)
            .Select(a => new
            {
                a.Id,
                a.Nombre,
                a.Descripcion,
                a.Categoria,
                a.Porcion,
                a.Calorias,
                a.Proteinas,
                a.Carbohidratos,
                a.Grasas,
                a.Fibra,
                a.FechaRegistro,
                a.Estado
            })
            .ToListAsync();

        return Ok(alimentos);
    }

    // GET: api/alimentos/1
    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerAlimento(int id)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var alimento = await context.Alimentos
            .AsNoTracking()
            .Where(a => a.Id == id && a.Estado == true)
            .Select(a => new
            {
                a.Id,
                a.Nombre,
                a.Descripcion,
                a.Categoria,
                a.Porcion,
                a.Calorias,
                a.Proteinas,
                a.Carbohidratos,
                a.Grasas,
                a.Fibra,
                a.FechaRegistro,
                a.Estado
            })
            .FirstOrDefaultAsync();

        if (alimento == null)
        {
            return NotFound(new
            {
                mensaje = "No se encontro el alimento solicitado."
            });
        }

        return Ok(alimento);
    }

    // POST: api/alimentos
    [HttpPost]
    public async Task<IActionResult> RegistrarAlimento(
        [FromBody] AlimentoRequest solicitud)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var nombre = solicitud.Nombre.Trim();

        bool existe = await context.Alimentos
            .AnyAsync(a => a.Nombre.ToLower() == nombre.ToLower());

        if (existe)
        {
            return Conflict(new
            {
                mensaje = "Ya existe un alimento con ese nombre."
            });
        }

        var alimento = new Alimento
        {
            Nombre = nombre,
            Descripcion = solicitud.Descripcion?.Trim(),
            Categoria = solicitud.Categoria?.Trim(),
            Porcion = solicitud.Porcion.Trim(),
            Calorias = solicitud.Calorias,
            Proteinas = solicitud.Proteinas,
            Carbohidratos = solicitud.Carbohidratos,
            Grasas = solicitud.Grasas,
            Fibra = solicitud.Fibra,
            FechaRegistro = DateTime.Now,
            Estado = true
        };

        context.Alimentos.Add(alimento);

        await context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(ObtenerAlimento),
            new { id = alimento.Id },
            new
            {
                mensaje = "Alimento registrado correctamente.",
                alimento.Id,
                alimento.Nombre
            }
        );
    }

    // PUT: api/alimentos/1
    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarAlimento(
        int id,
        [FromBody] AlimentoRequest solicitud)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var alimento = await context.Alimentos
            .FirstOrDefaultAsync(a => a.Id == id && a.Estado == true);

        if (alimento == null)
        {
            return NotFound(new
            {
                mensaje = "No se encontro el alimento solicitado."
            });
        }

        var nombre = solicitud.Nombre.Trim();

        bool nombreExiste = await context.Alimentos
            .AnyAsync(a => a.Id != id &&
                a.Nombre.ToLower() == nombre.ToLower());

        if (nombreExiste)
        {
            return Conflict(new
            {
                mensaje = "Ya existe otro alimento con ese nombre."
            });
        }

        alimento.Nombre = nombre;
        alimento.Descripcion = solicitud.Descripcion?.Trim();
        alimento.Categoria = solicitud.Categoria?.Trim();
        alimento.Porcion = solicitud.Porcion.Trim();
        alimento.Calorias = solicitud.Calorias;
        alimento.Proteinas = solicitud.Proteinas;
        alimento.Carbohidratos = solicitud.Carbohidratos;
        alimento.Grasas = solicitud.Grasas;
        alimento.Fibra = solicitud.Fibra;

        await context.SaveChangesAsync();

        return Ok(new
        {
            mensaje = "Alimento actualizado correctamente.",
            alimento.Id,
            alimento.Nombre
        });
    }

    // DELETE: api/alimentos/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DesactivarAlimento(int id)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var alimento = await context.Alimentos
            .FirstOrDefaultAsync(a => a.Id == id && a.Estado == true);

        if (alimento == null)
        {
            return NotFound(new
            {
                mensaje = "No se encontro el alimento solicitado."
            });
        }

        // Desactivacion logica
        alimento.Estado = false;

        await context.SaveChangesAsync();

        return Ok(new
        {
            mensaje = "Alimento desactivado correctamente.",
            alimento.Id,
            alimento.Nombre
        });
    }
}

// Modelo para recibir los datos enviados a la API
public class AlimentoRequest
{
    [Required]
    [StringLength(120)]
    public string Nombre { get; set; } = "";

    [StringLength(300)]
    public string? Descripcion { get; set; }

    [StringLength(80)]
    public string? Categoria { get; set; }

    [Required]
    [StringLength(50)]
    public string Porcion { get; set; } = "";

    [Range(0, 99999999)]
    public decimal Calorias { get; set; }

    [Range(0, 99999999)]
    public decimal Proteinas { get; set; }

    [Range(0, 99999999)]
    public decimal Carbohidratos { get; set; }

    [Range(0, 99999999)]
    public decimal Grasas { get; set; }

    [Range(0, 99999999)]
    public decimal Fibra { get; set; }
}
