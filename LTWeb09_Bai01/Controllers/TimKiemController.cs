using LTWeb09_Bai01.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb09_Bai01.Controllers
{
    public class TimKiemController : Controller
    {
        QL_SachEntities data = new QL_SachEntities();

        [HttpGet]
        public ActionResult TimKiemNangCao(string TuKhoa, int? MaCD, int? Gia)
        {
            ViewBag.ChuDe = data.ChuDes.ToList();

            if (Request.QueryString.Count == 0)
            {
                return View(new List<Sach>());
            }

            if (!Gia.HasValue)
            {
                ViewBag.Error = "Vui lòng chọn khoảng giá trước khi tìm kiếm.";
                return View(new List<Sach>());
            }

            var sach = data.Saches.AsQueryable();

            if (!string.IsNullOrEmpty(TuKhoa))
                sach = sach.Where(s => s.TenSach.Contains(TuKhoa));

            if (MaCD.HasValue && MaCD.Value != 0)
                sach = sach.Where(s => s.MaChuDe == MaCD.Value);

            switch (Gia)
            {
                case 1:
                    sach = sach.Where(s => s.GiaBan <= 10000);
                    break;
                case 2:
                    sach = sach.Where(s => s.GiaBan > 10000 && s.GiaBan <= 20000);
                    break;
                case 3:
                    sach = sach.Where(s => s.GiaBan > 20000 && s.GiaBan <= 40000);
                    break;
                case 4:
                    sach = sach.Where(s => s.GiaBan > 40000);
                    break;
            }

            return View(sach.ToList());
        }
    }
}