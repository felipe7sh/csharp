using jogosmvc.Context;
using jogosmvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace jogosmvc.Controllers
{
    public class JogosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public JogosController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var acao = context.RouteData.Values["action"]?.ToString();
            if (acao != "Index" && HttpContext.Session.GetString("Email") == null)
            {
                context.Result = RedirectToAction("Login", "Usuarios");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Jogos.AsNoTracking().ToListAsync());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Jogo jogo)
        {
            ValidarImagem(jogo);
            if (!ModelState.IsValid)
            {
                return View(jogo);
            }

            if (jogo.ImagemArquivo != null)
            {
                jogo.imagemUrl = await SalvarImagem(jogo.ImagemArquivo);
            }

            _context.Add(jogo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jogo = await _context.Jogos.AsNoTracking()
                .FirstOrDefaultAsync(x => x.id == id);

            if (jogo == null)
            {
                return NotFound();
            }

            return View(jogo);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jogo = await _context.Jogos.FindAsync(id);
            if (jogo == null)
            {
                return NotFound();
            }

            return View(jogo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Jogo jogo)
        {
            if (id != jogo.id)
            {
                return NotFound();
            }

            var jogoExistente = await _context.Jogos.FindAsync(id);
            if (jogoExistente == null)
            {
                return NotFound();
            }

            ValidarImagem(jogo);
            if (!ModelState.IsValid)
            {
                jogo.imagemUrl = jogo.imagemUrl ?? jogoExistente.imagemUrl;
                return View(jogo);
            }

            var imagemAnterior = jogoExistente.imagemUrl;

            if (jogo.ImagemArquivo != null)
            {
                jogo.imagemUrl = await SalvarImagem(jogo.ImagemArquivo);
            }
            else if (string.IsNullOrWhiteSpace(jogo.imagemUrl))
            {
                jogo.imagemUrl = imagemAnterior;
            }

            jogoExistente.nome = jogo.nome;
            jogoExistente.plataforma = jogo.plataforma;
            jogoExistente.imagemUrl = jogo.imagemUrl;
            jogoExistente.tamanhoGb = jogo.tamanhoGb;
            jogoExistente.genero = jogo.genero;

            await _context.SaveChangesAsync();

            if (jogo.ImagemArquivo != null)
            {
                ExcluirImagemLocal(imagemAnterior);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jogo = await _context.Jogos.AsNoTracking()
                .FirstOrDefaultAsync(x => x.id == id);

            if (jogo == null)
            {
                return NotFound();
            }

            return View(jogo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var jogo = await _context.Jogos.FindAsync(id);
            if (jogo != null)
            {
                var imagem = jogo.imagemUrl;
                _context.Jogos.Remove(jogo);
                await _context.SaveChangesAsync();
                ExcluirImagemLocal(imagem);
            }

            return RedirectToAction(nameof(Index));
        }


        private void ValidarImagem(Jogo jogo)
        {
            if (jogo.ImagemArquivo != null)
            {
                var extensao = Path.GetExtension(jogo.ImagemArquivo.FileName).ToLowerInvariant();
                var extensoesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                if (!extensoesPermitidas.Contains(extensao))
                {
                    ModelState.AddModelError(nameof(jogo.ImagemArquivo), "Use uma imagem JPG, PNG ou WEBP");
                }

                if (jogo.ImagemArquivo.Length == 0)
                {
                    ModelState.AddModelError(nameof(jogo.ImagemArquivo), "Selecione um arquivo de imagem válido");
                }
                else if (jogo.ImagemArquivo.Length > 10 * 1024 * 1024)
                {
                    ModelState.AddModelError(nameof(jogo.ImagemArquivo), "A imagem deve ter no máximo 10 MB");
                }
            }

            if (!string.IsNullOrWhiteSpace(jogo.imagemUrl) &&
                !jogo.imagemUrl.StartsWith("/uploads/jogos/", StringComparison.OrdinalIgnoreCase) &&
                (!Uri.TryCreate(jogo.imagemUrl, UriKind.Absolute, out var uri) ||
                 (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)))
            {
                ModelState.AddModelError(nameof(jogo.imagemUrl), "Informe um link de imagem HTTP ou HTTPS válido");
            }
        }

        private async Task<string> SalvarImagem(IFormFile arquivo)
        {
            var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
            var extensoesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (!extensoesPermitidas.Contains(extensao))
            {
                throw new InvalidOperationException("Formato de imagem não permitido.");
            }

            var pasta = Path.Combine(_environment.WebRootPath, "uploads", "jogos");
            Directory.CreateDirectory(pasta);

            var nomeArquivo = $"{Guid.NewGuid()}{extensao}";
            var caminho = Path.Combine(pasta, nomeArquivo);

            await using var stream = new FileStream(caminho, FileMode.Create);
            await arquivo.CopyToAsync(stream);

            return $"/uploads/jogos/{nomeArquivo}";
        }

        private void ExcluirImagemLocal(string? caminhoImagem)
        {
            if (string.IsNullOrWhiteSpace(caminhoImagem) ||
                !caminhoImagem.StartsWith("/uploads/jogos/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var caminho = Path.Combine(
                _environment.WebRootPath,
                caminhoImagem.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

            if (System.IO.File.Exists(caminho))
            {
                System.IO.File.Delete(caminho);
            }
        }
    }
}
