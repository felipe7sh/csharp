using jogosmvc.Context;
using jogosmvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace jogosmvc.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var acao = context.RouteData.Values["action"]?.ToString();
            if (acao != "Login" && acao != "Cadastro" && acao != "Sair" && HttpContext.Session.GetString("Email") == null)
            {
                context.Result = RedirectToAction("Login", "Usuarios");
            }
        }
        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            if (HttpContext.Session.GetString("Email") != null)
            {
                return RedirectToAction("Index", "Jogos");
            }
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Usuario usuario, string? returnUrl)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            var salvo = await _context.Usuarios.FirstOrDefaultAsync(x =>
                x.Email == usuario.Email && x.Senha == usuario.Senha);

            if (salvo == null)
            {
                ModelState.AddModelError(string.Empty, "E-mail ou senha incorretos.");
                return View(usuario);
            }

            HttpContext.Session.SetString("Email", salvo.Email);

            if (Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }
            return RedirectToAction("Index", "Jogos");
        }
        [HttpGet]
        public IActionResult Cadastro()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastro(Usuario usuario)
        {
            if (await _context.Usuarios.AnyAsync(x => x.Email == usuario.Email))
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
            }

            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            usuario.id = 0;
            _context.Add(usuario);
            await _context.SaveChangesAsync();
            HttpContext.Session.SetString("Email", usuario.Email);
            return RedirectToAction("Index", "Jogos");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sair()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Usuarios.ToListAsync());
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if (await _context.Usuarios.AnyAsync(x => x.Email == usuario.Email && x.id != usuario.id))
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(usuario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int? id) {
            if (id ==null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(x => x.id == id);
            if (usuario == null) 
            {
                return NotFound();
            }
            return View(usuario);
        }
        [HttpGet]
        public async Task<IActionResult> Edit (int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }
            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit(int? id, Usuario usuario)
        {
            if (id == null || id != usuario.id)
            {
                return NotFound();
            }
            if (await _context.Usuarios.AnyAsync(x => x.Email == usuario.Email && x.id != usuario.id))
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
            }

            if (ModelState.IsValid)
            {
                _context.Update(usuario);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(usuario);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
           
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(x => x.id == id);

            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Remove(usuario);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
