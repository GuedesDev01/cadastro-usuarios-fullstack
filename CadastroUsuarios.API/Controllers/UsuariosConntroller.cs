using Microsoft.AspNetCore.Mvc;
using CadastroUsuarios.API.Data;
using CadastroUsuarios.API.Models;
using CadastroUsuarios.API.Security;
using CadastroUsuarios.API.DTOs;


namespace CadastroUsuarios.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

     [HttpGet]
public IActionResult Get()
{
    var usuarios = _context.Usuarios
        .Select(u => new UsuarioResponseDTO
        {
            Id = u.Id,
            Nome = u.Nome,
            Email = u.Email,
            DataCriacao = u.DataCriacao
        })
        .ToList();

    return Ok(usuarios);
}


       [HttpGet("{id}")]
      public IActionResult GetById(int id)
  {
    var usuario = _context.Usuarios
        .Where(u => u.Id == id)
        .Select(u => new UsuarioResponseDTO
        {
            Id = u.Id,
            Nome = u.Nome,
            Email = u.Email,
            DataCriacao = u.DataCriacao
        })
        .FirstOrDefault();

    if (usuario == null)
        return NotFound();

    return Ok(usuario);
}


   [HttpPost]
public IActionResult Post(Usuario usuario)
{
    usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
    usuario.DataCriacao = DateTime.UtcNow;

    _context.Usuarios.Add(usuario);
    _context.SaveChanges();

    var response = new UsuarioResponseDTO
    {
        Id = usuario.Id,
        Nome = usuario.Nome,
        Email = usuario.Email,
        DataCriacao = usuario.DataCriacao
    };

    return CreatedAtAction(nameof(GetById), new { id = usuario.Id }, response);
}

  [HttpPut("{id}")]
public IActionResult Put(int id, Usuario usuario)
{
    var usuarioBanco = _context.Usuarios.Find(id);

    if (usuarioBanco == null)
        return NotFound();

    usuarioBanco.Nome = usuario.Nome;
    usuarioBanco.Email = usuario.Email;

    if (!string.IsNullOrEmpty(usuario.Senha))
    {
        usuarioBanco.Senha = PasswordHasher.Hash(usuario.Senha);
    }

    _context.SaveChanges();
    return NoContent();
}

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var usuario = _context.Usuarios.Find(id);

            if (usuario == null)
                return NotFound();

            _context.Usuarios.Remove(usuario);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
