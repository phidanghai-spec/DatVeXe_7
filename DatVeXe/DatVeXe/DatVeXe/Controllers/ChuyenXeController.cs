using DatVeXe.Models;
using System;
using System.Data.Entity.SqlServer; // cần để dùng SqlFunctions
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity; // Added for Include

namespace nam.Controllers
{
    public class ChuyenXeController : Controller
    {
        private readonly CNPMEntities3 db = new CNPMEntities3();

        [HttpGet]

        public JsonResult LocChuyenXe(string gioDi, decimal? giaVeMin, decimal? giaVeMax, string diemDon, string diemTra)
        {


            var query = from cx in db.ChuyenXes
                        join tx in db.TuyenXes on cx.MaTuyen equals tx.MaTuyen
                        select new
                        {
                            cx.MaChuyen,
                            cx.GioKhoiHanh,
                            cx.Gia,
                            cx.SoLuongGhe,
                            cx.TrangThai,
                            tx.DiemDi,
                            tx.DiemDen
                        };

            // Lọc theo giờ đi (VD: "6-12")
            if (!string.IsNullOrEmpty(gioDi))
            {
                var parts = gioDi.Split('-');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int gioStart) &&
                    int.TryParse(parts[1], out int gioEnd))
                {
                    query = query.Where(x =>
                        x.GioKhoiHanh != null &&
                        x.GioKhoiHanh.Value.Hours >= gioStart &&
                        x.GioKhoiHanh.Value.Hours < gioEnd);
                }
            }

            if (giaVeMin.HasValue)
            {
                query = query.Where(x => x.Gia >= giaVeMin.Value);
            }

            if (giaVeMax.HasValue)
            {
                query = query.Where(x => x.Gia <= giaVeMax.Value);
            }

            if (!string.IsNullOrEmpty(diemDon))
            {
                query = query.Where(x => x.DiemDi.Contains(diemDon));
            }

            if (!string.IsNullOrEmpty(diemTra))
            {
                query = query.Where(x => x.DiemDen.Contains(diemTra));
            }

            return Json(query.ToList(), JsonRequestBehavior.AllowGet);
        }

        public ActionResult Create()
        {
            ViewBag.MaTuyen = new SelectList(db.TuyenXes, "MaTuyen", "TenTuyen"); // hoặc dùng DiemDi + DiemDen
            return View();
        }

        public ActionResult Filter(string diemDi, string diemDen, decimal? giaMin, decimal? giaMax, DateTime? ngayDi)
        {
            var chuyenXes = db.ChuyenXes.Include(x => x.TuyenXe).AsQueryable();

            if (!string.IsNullOrWhiteSpace(diemDi))
                chuyenXes = chuyenXes.Where(x => x.TuyenXe.DiemDi.Trim().ToLower().Contains(diemDi.Trim().ToLower()));

            if (!string.IsNullOrWhiteSpace(diemDen))
                chuyenXes = chuyenXes.Where(x => x.TuyenXe.DiemDen.Trim().ToLower().Contains(diemDen.Trim().ToLower()));

            if (giaMin.HasValue)
                chuyenXes = chuyenXes.Where(x => x.Gia.HasValue && x.Gia >= giaMin.Value);

            if (giaMax.HasValue)
                chuyenXes = chuyenXes.Where(x => x.Gia.HasValue && x.Gia <= giaMax.Value);

            if (ngayDi.HasValue)
                chuyenXes = chuyenXes.Where(x => x.NgayDi.HasValue && System.Data.Entity.DbFunctions.TruncateTime(x.NgayDi) == ngayDi.Value);

            ViewBag.IsSearchResult = true;
            return View("~/Views/Home/Index.cshtml", chuyenXes.ToList());
        }
    }
}
