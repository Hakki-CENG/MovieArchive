using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieArchiveApp.Data;
using MovieArchiveApp.Models;

namespace MovieArchiveApp.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        // Veritabanı ve dosya yükleme işlemlerini başlatıyoruz
        public MoviesController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // 1. LİSTELEME İŞLEMİ (Ana Sayfa)
        public async Task<IActionResult> Index()
        {
            return View(await _context.Movies.ToListAsync());
        }

        // 2. EKLEME SAYFASINI AÇMA
        public IActionResult Create()
        {
            return View();
        }

        // 3. EKLEME İŞLEMİNİ YAPMA (Çökmelere Karşı Korumalı)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Eğer bir afiş resmi seçilmişse onu klasöre kaydet
                    if (movie.PosterFile != null)
                    {
                        // Klasör yolunu garantiye alıyoruz (Null hatasını önler)
                        string wwwRootPath = _hostEnvironment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                        // Dosya adındaki Türkçe karakter veya boşluk hatalarını önlemek için tamamen benzersiz bir isim (Guid) üretiyoruz
                        string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(movie.PosterFile.FileName);

                        string imageFolder = Path.Combine(wwwRootPath, "images");
                        string path = Path.Combine(imageFolder, uniqueFileName);

                        // Eğer images adında bir klasör yoksa, oluştur
                        if (!Directory.Exists(imageFolder))
                        {
                            Directory.CreateDirectory(imageFolder);
                        }

                        // Resmi klasöre kopyala
                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await movie.PosterFile.CopyToAsync(fileStream);
                        }

                        // Resmin yolunu veritabanına kaydet
                        movie.PosterUrl = "/images/" + uniqueFileName;
                    }

                    _context.Add(movie);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // Eğer bir hata olursa localhost'u kapatma, hatayı ekranda göster
                    ModelState.AddModelError("", "Resim yüklenirken bir hata oluştu: " + ex.Message);
                }
            }
            return View(movie);
        }

        // 4. GÜNCELLEME SAYFASINI AÇMA
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            return View(movie);
        }

        // 5. GÜNCELLEME İŞLEMİNİ YAPMA (Çökmelere Karşı Korumalı)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Eğer yeni bir afiş seçildiyse onu da güncelle
                    if (movie.PosterFile != null)
                    {
                        string wwwRootPath = _hostEnvironment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                        string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(movie.PosterFile.FileName);
                        string imageFolder = Path.Combine(wwwRootPath, "images");
                        string path = Path.Combine(imageFolder, uniqueFileName);

                        if (!Directory.Exists(imageFolder))
                        {
                            Directory.CreateDirectory(imageFolder);
                        }

                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await movie.PosterFile.CopyToAsync(fileStream);
                        }

                        movie.PosterUrl = "/images/" + uniqueFileName;
                    }

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // Çökmeyi engelle ve hatayı ekrana yazdır
                    ModelState.AddModelError("", "Güncelleme sırasında bir hata oluştu: " + ex.Message);
                }
            }
            return View(movie);
        }

        // 6. SİLME İŞLEMİ
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}