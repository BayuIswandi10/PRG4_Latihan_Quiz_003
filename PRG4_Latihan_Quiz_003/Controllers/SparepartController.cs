using Microsoft.AspNetCore.Mvc;
using PRG4_Latihan_Quiz_003.Models;

namespace PRG4_Latihan_Quiz_003.Controllers
{
    public class SparepartController : Controller
    {
        private readonly Sparepart _sparepartRepository;
        public SparepartController(IConfiguration configuration)
        {
            _sparepartRepository = new Sparepart(configuration);
        }
        public IActionResult Index()
        {
            var mobilList = _sparepartRepository.GetAllMobil();
            ViewBag.MobilList = mobilList; // Set the ViewBag here

            return View(_sparepartRepository.GetAllData());
        }
        [HttpGet]
        public IActionResult Create()
        {
            var mobilList = _sparepartRepository.GetAllMobil();
            ViewBag.MobilList = mobilList; // Set the ViewBag here

            return View();
        }

        [HttpPost]
        public IActionResult Create(SparepartModel sparepartModel)
        {
            if (ModelState.IsValid)
            {
                _sparepartRepository.insertData(sparepartModel);
                TempData["SuccessMessage"] = "Data berhasil ditambahkan!";
                return RedirectToAction("Index");
            }
            var mobilList = _sparepartRepository.GetAllMobil();

            ViewBag.MobilList = mobilList;
            return View(sparepartModel);
        }

        [HttpGet]
        public IActionResult Edit(string id)
        {
            SparepartModel sparepartModel = _sparepartRepository.getData(id);
            if (sparepartModel == null)
            {
                return NotFound();
            }
            ViewBag.MobilList = _sparepartRepository.GetAllMobil();

            return View(sparepartModel);
        }
        [HttpPost]
        public IActionResult Edit(SparepartModel sparepartModel)
        {
            if (ModelState.IsValid)
            {
                SparepartModel newsparepartModel = _sparepartRepository.getData(sparepartModel.partNumber);

                if (newsparepartModel == null)
                {
                    return NotFound();
                }

                newsparepartModel.partDesc = sparepartModel.partDesc;
                newsparepartModel.idMobil = sparepartModel.idMobil;
                newsparepartModel.stok = sparepartModel.stok;

                _sparepartRepository.updateData(newsparepartModel);
                TempData["SuccessMessage"] = "sparepartModel Berhasil diUpdate";
                return RedirectToAction("Index");
            }
            return View(sparepartModel);
        }

        [HttpPost]
        public IActionResult Delete(string id)
        {
            var response = new { success = false, message = "Gagal menghapus SparepartModel." };

            try
            {
                if (id != null)
                {
                    _sparepartRepository.deleteData(id);
                    response = new { success = true, message = "SparepartModel berhasil dihapus." };
                }
                else
                {
                    response = new { success = false, message = "SparepartModel tidak ditemukan." };
                }
            }
            catch (Exception ex)
            {
                response = new { success = false, message = ex.Message };
            }

            return Json(response);
        }
    }
}
