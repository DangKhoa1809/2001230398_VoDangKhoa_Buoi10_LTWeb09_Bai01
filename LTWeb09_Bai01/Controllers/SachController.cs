using LTWeb09_Bai01.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace LTWeb09_Bai01.Controllers
{
    public class SachController : Controller
    {
        QL_SachEntities data = new QL_SachEntities();
        // GET: Sach
        public ActionResult TrangChu()
        {
            var dsSach = data.Saches.OrderByDescending(s => s.NgayCapNhat).Take(6).ToList();
            return View(dsSach);
        }

        public ActionResult DSMenu_ChuDe()
        {
            var dsCD = data.ChuDes.OrderBy(cd => cd.TenChuDe).ToList();
            return PartialView("_DSMenu_ChuDe", dsCD);
        }

        public ActionResult DSMenu_NXB()
        {
            var dsNXB = data.NhaXuatBans.OrderBy(nxb => nxb.TenNXB).ToList();
            return PartialView("_DSMenu_NXB", dsNXB);
        }

        public ActionResult ChiTiet(int masach)
        {
            var sach = data.Saches
                .Include(s => s.ThamGias.Select(t => t.TacGia))
                .FirstOrDefault(s => s.MaSach == masach);

            if (sach == null)
                return HttpNotFound();

            ViewBag.TacGias = sach.ThamGias.ToList();

            var cungChuDe = data.Saches.Where(s => s.MaChuDe == sach.MaChuDe && s.MaSach != masach).ToList();

            var cungNXB = data.Saches.Where(s => s.MaNXB == sach.MaNXB && s.MaSach != masach).ToList();

            ViewBag.CungChuDe = cungChuDe;
            ViewBag.CungNXB = cungNXB;

            return View(sach);
        }
    }
}