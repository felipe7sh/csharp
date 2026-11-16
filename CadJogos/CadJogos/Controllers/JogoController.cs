using CadJogos.Context;
using CadJogos.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CadJogos.Controllers
{
    public class JogoController : Controller
    {
        private readonly AppDbContext _context;

        public JogoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Produtos
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            //Retorna toda lista de produtos para ser apresentada na view
            return View(await _context.Jogos.ToListAsync());
        }

        // GET: Produtos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Produtos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Jogo jogo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(jogo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(jogo);
        }

        //get - capturar dados do produto referente ao id, e inviar para a view
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            // int? significa que pode chegar algum valor nulo
            // agora vamos verificar se o id ixiste
            if (id == null)
            {
                return NotFound();
            }

            var produto = await _context.Jogos.FirstOrDefaultAsync(x => x.Id == id);

            // se produto nao existir no banco, retorna 404
            if (produto == null)
            {
                return NotFound();
            }

            // se correu tudo  bem, pegue o produto e entregue para a view
            return View(produto);
        }

        //get edit produto 
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            // buscar no banco de dados as formaçoes do produto conforme id
            var produto = await _context.Jogos.FindAsync(id);

            if (produto == null)
            {
                return NotFound();
            }

            //capturando os dados do banco, vamos enviar para a view
            return View(produto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Jogo jogo)
        {
            if (id != jogo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(jogo);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(jogo);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produto = await _context.Jogos.FirstOrDefaultAsync(x => x.Id == id);

            if (produto == null)
            {
                return NotFound();
            }

            return View(produto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var produto = await _context.Jogos.FindAsync(id);
            if (produto != null)
            {
                _context.Remove(produto);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
