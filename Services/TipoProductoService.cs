using System.Collections.Generic;
using System.Linq;
using ServicioClientesSOA.Data;
using ServicioClientesSOA.Models;

namespace ServicioClientesSOA.Services;

public class TipoProductoService : ITipoProductoService
{
    private readonly AppDbContext _context;

    public TipoProductoService(AppDbContext context)
    {
        _context = context;
    }

    public List<TipoProducto> ListarTiposProducto()
    {
        return _context.TiposProducto.ToList();
    }

    public TipoProducto ObtenerTipoProducto(int id)
    {
        return _context.TiposProducto.FirstOrDefault(t => t.Id == id);
    }

    public void InsertarTipoProducto(TipoProducto tipoProducto)
    {
        _context.TiposProducto.Add(tipoProducto);
        _context.SaveChanges();
    }

    public void ActualizarTipoProducto(TipoProducto tipoProducto)
    {
        var existente = _context.TiposProducto.FirstOrDefault(t => t.Id == tipoProducto.Id);
        if (existente != null)
        {
            existente.Tipo = tipoProducto.Tipo;
            _context.SaveChanges();
        }
    }

    public void EliminarTipoProducto(int id)
    {
        var tipoProducto = _context.TiposProducto.FirstOrDefault(t => t.Id == id);
        if (tipoProducto != null)
        {
            _context.TiposProducto.Remove(tipoProducto);
            _context.SaveChanges();
        }
    }
}
