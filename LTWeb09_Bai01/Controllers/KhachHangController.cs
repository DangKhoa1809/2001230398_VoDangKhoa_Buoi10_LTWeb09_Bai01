using LTWeb09_Bai01.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb09_Bai01.Controllers
{
    public class KhachHangController : Controller
    {
        // GET: KhachHang
        QL_SachEntities data = new QL_SachEntities();

        [HttpGet]
        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(KhachHang kh, string MatKhauNhapLai)
        {
            bool loi = false;

            if (string.IsNullOrEmpty(kh.HoTen))
            {
                ViewData["Loi1"] = "Vui lòng nhập họ tên";
                loi = true;
            }
            if (string.IsNullOrEmpty(kh.TaiKhoan))
            {
                ViewData["Loi2"] = "Vui lòng nhập tên đăng nhập";
                loi = true;
            }
            if (string.IsNullOrEmpty(kh.MatKhau))
            {
                ViewData["Loi3"] = "Vui lòng nhập mật khẩu";
                loi = true;
            }
            if (kh.MatKhau != MatKhauNhapLai)
            {
                ViewData["Loi4"] = "Mật khẩu nhập lại không khớp";
                loi = true;
            }
            if (string.IsNullOrEmpty(kh.Email))
            {
                ViewData["Loi5"] = "Vui lòng nhập email";
                loi = true;
            }
            else
            {
                string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!System.Text.RegularExpressions.Regex.IsMatch(kh.Email, pattern))
                {
                    ViewData["Loi5"] = "Email không hợp lệ. VD: example@gmail.com";
                    loi = true;
                }
            }

            if (string.IsNullOrEmpty(kh.DienThoai))
            {
                ViewData["Loi6"] = "Vui lòng nhập số điện thoại";
                loi = true;
            }

            if (!loi)
            {
                var tk = data.KhachHangs.SingleOrDefault(x => x.TaiKhoan == kh.TaiKhoan);
                if (tk != null)
                {
                    ViewBag.ThongBao = "Tên đăng nhập đã tồn tại, vui lòng chọn tên khác.";
                }
                else
                {
                    data.KhachHangs.Add(kh);
                    data.SaveChanges();
                    TempData["ThongBao"] = "Đăng ký thành công!";
                    return RedirectToAction("DangNhap");
                }
            }

            return View();
        }

        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangNhap(string TaiKhoan, string MatKhau)
        {
            ViewBag.TaiKhoan = TaiKhoan;

            if (string.IsNullOrEmpty(TaiKhoan))
                ViewData["Loi1"] = "Vui lòng nhập tên đăng nhập";
            else if (string.IsNullOrEmpty(MatKhau))
                ViewData["Loi2"] = "Vui lòng nhập mật khẩu";
            else
            {
                var kh = data.KhachHangs.SingleOrDefault(k => k.TaiKhoan == TaiKhoan && k.MatKhau == MatKhau);
                if (kh != null)
                {
                    Session["TaiKhoan"] = kh;
                    TempData["ThongBaoThanhCong"] = "Đăng nhập thành công!";
                    return RedirectToAction("TrangChu", "Sach");
                }
                else
                {
                    ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng.";
                }
            }
            return View();
        }

        public ActionResult DangXuat()
        {
            Session["TaiKhoan"] = null;
            return RedirectToAction("TrangChu", "Sach");
        }
    }
}