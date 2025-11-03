using LTWeb09_Bai01.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb09_Bai01.Controllers
{
    public class ChuDeController : Controller
    {
        QL_SachEntities data = new QL_SachEntities();
        // GET: ChuDe
        public ActionResult SachTheoCD(int MaCD)
        {
            var dsSach = data.Saches.Where(s => s.MaChuDe == MaCD).OrderBy(s => s.GiaBan).ToList();

            var tenChuDe = data.ChuDes.Where(cd => cd.MaChuDe == MaCD).Select(cd => cd.TenChuDe).FirstOrDefault();

            ViewBag.TenChuDe = tenChuDe;

            return View(dsSach);
        }
    }
}