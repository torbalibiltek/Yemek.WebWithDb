// Temel sistem işlevleri için gerekli ad alanı
using System;
// Liste gibi koleksiyon yapılarını kullanmak için gerekli ad alanı
using System.Collections.Generic;
// Hata ayıklama ve sistem tanılamaları için gerekli ad alanı
using System.Diagnostics;
// LINQ sorgularını (Any, Count vb.) kullanmak için gerekli ad alanı
using System.Linq;
// Asenkron programlama işlemleri için gerekli ad alanı
using System.Threading.Tasks;
// ASP.NET Core MVC temel bileşenleri için gerekli ad alanı
using Microsoft.AspNetCore.Mvc;
// Loglama (günlük tutma) işlemleri için gerekli ad alanı
using Microsoft.Extensions.Logging;
// Projedeki Model sınıflarına erişmek için gerekli ad alanı
using Yemek.Web.Models;
// Dosya yükleme işlemleri için IFormFile arayüzünü içeren ad alanı
using Microsoft.AspNetCore.Http;
// Dosya ve dizin işlemleri (Path, Directory vb.) için gerekli ad alanı
using System.IO;
using Yemek.Web.Data;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

// Kontrolcü sınıflarının bulunduğu ad alanı tanımlaması
namespace Yemek.Web.Controllers
{
    // Tarif işlemlerini yönetecek olan ve Controller sınıfından türetilen sınıf
    public class TarifController : Controller
    {
        // Uygulama çalıştığı sürece verileri hafızada tutacak statik tarif listesi
        public static List<Tarif> tarifler=new List<Tarif>();
        private readonly AppDbContext _appDbContext;
        // TarifController sınıfının yapıcı metodu (Constructor)
        public TarifController(AppDbContext appDbContext)
        {
           _appDbContext=appDbContext;
        }


        // Tariflerin listelendiği ana sayfa aksiyonu
        public IActionResult Index()
        {
           var tarifler=_appDbContext.Tarifler.ToList();
            // Tarifler listesini Index view'ına model olarak gönderir
            return View(tarifler);
        }
        // Yeni tarif oluşturma sayfasını görüntüleyen aksiyon (GET)
        public IActionResult Create()
        {
            // Boş bir Create sayfasını döndürür
            return View();
        }
        // Formdan gelen verileri işleyen aksiyon (POST)
        [HttpPost]
        // Tarif verilerini ve yüklenen fotoğraf dosyasını parametre olarak alır
        public IActionResult Create(Tarif tarif,IFormFile Foto)
        {
            if(ModelState.IsValid){
            // Eğer bir dosya seçilmişse (null değilse)
            if (Foto != null)
            {
                // Yüklenen dosyanın uzantısını alır (.jpg, .png vb.)
                var uzanti=Path.GetExtension(Foto.FileName);
                // Dosyaya benzersiz bir isim (GUID) verip uzantısını ekler
                var yeniAd=Guid.NewGuid()+"."+uzanti;
                // Dosyanın kaydedileceği tam fiziksel yolu oluşturur (wwwroot/images altı)
                var yol=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\images",yeniAd);
                // Dosya tipinin sadece png veya jpg olup olmadığını kontrol eder
                if (Foto.ContentType == "image/png" || Foto.ContentType == "image/jpg")
                {
                    // Belirlenen yola dosyayı yazmak için bir akış (stream) oluşturur
                    using(var stream=new FileStream(yol, FileMode.Create))
                    {
                        // Hata oluşma ihtimaline karşı try-catch bloğu
                        try
                        {
                            // Dosyayı sunucudaki fiziksel konuma kopyalar
                            Foto.CopyTo(stream);  
                            tarif.Foto=yeniAd;
                            _appDbContext.Tarifler.Add(tarif);
                            _appDbContext.SaveChanges();
                            
                            // İşlem başarılıysa Index sayfasına yönlendirir
                            return RedirectToAction("Index","Tarif");
                        }
                        // Hata durumunda çalışacak blok
                        catch (Exception ex)
                        {
                            
                            // Hata mesajını arayüze göndermek için ViewBag kullanır
                            ViewBag.Hata="Kayıt Hatası : "+ex.Message;
                        }
                        
                    }
                }
                // Dosya tipi uygun değilse hata mesajı verir
                else {ViewBag.Hata="Sadece jpg yada png yükkle!";}

            }
            // Dosya seçilmemişse hata mesajı verir
            else {ViewBag.Hata="Önce bir dosya yükle!";}        
    
            // Hata durumunda aynı sayfayı tekrar gösterir
            }
            return View(tarif);
        }
       
       public IActionResult Edit(int id)
        {
            if(id!=null){
                var tarif=_appDbContext.Tarifler.FirstOrDefault(x=>x.Id==id);
                if (tarif != null)
                {
                    return View(tarif);
                }
            }
            return NotFound();
        }
        [HttpPost]
        public IActionResult Edit(Tarif tarif,IFormFile Fotom)
        {
            if (Fotom == null)
            {
                var tarifim=tarifler.FirstOrDefault(x=>x.Id==tarif.Id);
                tarifler.Remove(tarifim);
                tarifler.Add(tarif);
                return RedirectToAction("Index","Tarif");
            }
            else
            {
                 // Yüklenen dosyanın uzantısını alır (.jpg, .png vb.)
                var uzanti=Path.GetExtension(Fotom.FileName);
                // Dosyaya benzersiz bir isim (GUID) verip uzantısını ekler
                var yeniAd=Guid.NewGuid()+"."+uzanti;
                // Dosyanın kaydedileceği tam fiziksel yolu oluşturur (wwwroot/images altı)
                var yol=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\images",yeniAd);
                // Dosya tipinin sadece png veya jpg olup olmadığını kontrol eder
                if (Fotom.ContentType == "image/png" || Fotom.ContentType == "image/jpg"|| Fotom.ContentType == "image/jpeg")
                {
                    // Belirlenen yola dosyayı yazmak için bir akış (stream) oluşturur
                    using(var stream=new FileStream(yol, FileMode.Create))
                    {
                        // Hata oluşma ihtimaline karşı try-catch bloğu
                        try
                        {
                            // Dosyayı sunucudaki fiziksel konuma kopyalar
                            Fotom.CopyTo(stream);  
                            // Eski Fotoyu silmek için
                            var tarifim=tarifler.FirstOrDefault(x=>x.Id==tarif.Id);
                            var eskiYol=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\images",tarifim.Foto);
                            System.IO.File.Delete(eskiYol);
                            tarifler.Remove(tarifim);

                            // Tarif nesnesinin Fotoğraf ismini yeni oluşturulan isimle günceller
                            tarif.Foto=yeniAd;
                            // Güncellenmiş tarif nesnesini listeye ekler
                            tarifler.Add(tarif);
                            // İşlem başarılıysa Index sayfasına yönlendirir
                            return RedirectToAction("Index","Tarif");
                        }
                        // Hata durumunda çalışacak blok
                        catch (Exception ex)
                        {
                            
                            // Hata mesajını arayüze göndermek için ViewBag kullanır
                            ViewBag.Hata="Kayıt Hatası : "+ex.Message;
                        }
                        
                    }
                }
                // Dosya tipi uygun değilse hata mesajı verir
                else {ViewBag.Hata="Sadece jpg yada png yükkle!";}
            }

            return View(tarif);
        }
       
       
        // Sayfa önbelleğe alma ayarları (Hata sayfası için önbellekleme kapalı)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        // Hata durumunda çalışacak aksiyon
        public IActionResult Error()
        {
            // Hata mesajını içeren View'ı döndürür
            return View("Error!");
        }
    }
}