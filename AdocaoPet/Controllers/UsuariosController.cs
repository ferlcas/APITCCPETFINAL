using AdocaoPet.Data;
using AdocaoPet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdocaoPet.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly DataContext _context;

        public UsuariosController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            List<Usuario> lista = await _context.TB_USUARIOS.ToListAsync();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSingle(int id)
        {
            Usuario? u = await _context.TB_USUARIOS.FirstOrDefaultAsync(x => x.Id == id);
            if (u == null)
                return NotFound("Usuário não encontrado");
            return Ok(u);
        }

        [HttpGet("GetPorNomeAproximado/{nome}")]
        public async Task<IActionResult> GetPorNomeAproximado(string nome)
        {
            List<Usuario> lista = await _context.TB_USUARIOS
                .Where(x => x.Nome.ToLower().Contains(nome.ToLower()))
                .ToListAsync();
            return Ok(lista);
        }

        [HttpGet("ordenar")]
        public async Task<IActionResult> Ordenar()
        {
            List<Usuario> lista = await _context.TB_USUARIOS.OrderBy(x => x.Nome).ToListAsync();
            return Ok(lista);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Usuario novo)
        {
            if (!novo.ValidarCpf())
                return BadRequest("O CPF deve ter 11 caracteres");

            novo.DataCadastro = DateTime.Now;
            await _context.TB_USUARIOS.AddAsync(novo);
            await _context.SaveChangesAsync();
            return Ok(novo.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Update(Usuario u)
        {
            _context.TB_USUARIOS.Update(u);
            int linhasAfetadas = await _context.SaveChangesAsync();
            return Ok(linhasAfetadas);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            Usuario? u = await _context.TB_USUARIOS.FirstOrDefaultAsync(x => x.Id == id);
            if (u == null)
                return NotFound();

            _context.TB_USUARIOS.Remove(u);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}