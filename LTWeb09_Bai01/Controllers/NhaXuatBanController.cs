using LTWeb09_Bai01.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb09_Bai01.Controllers
{
    public class NhaXuatBanController : Controller
    {
        // GET: NhaXuatBan
        QL_SachEntities data = new QL_SachEntities();
        public ActionResult SachTheoNXB(int maNXB)
        {
            var dsSach = data.Saches.Where(s => s.MaNXB == maNXB).OrderBy(s => s.GiaBan).ToList();

            var tenNXB = data.NhaXuatBans.Where(nxb => nxb.MaNXB == maNXB).Select(nxb => nxb.TenNXB).FirstOrDefault();

            ViewBag.TenNXB = tenNXB;

            return View(dsSach);
        }

    }
}