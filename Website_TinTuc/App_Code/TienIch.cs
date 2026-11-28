using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;

/// <summary>Các hàm tiện ích: mã hóa mật khẩu, xử lý ảnh tải lên, kiểm tra nội dung.</summary>
public static class TienIch
{
    private static readonly string[] DuoiAnhChoPhep = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    public const int KICH_THUOC_ANH_TOI_DA = 2 * 1024 * 1024; // 2 MB

    public static string TaoMuoi()
    {
        byte[] b = new byte[16];
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
        {
            rng.GetBytes(b);
        }
        return BitConverter.ToString(b).Replace("-", "");
    }

    /// <summary>SHA-256(muối + mật khẩu), trả về chuỗi hex in hoa 64 ký tự.</summary>
    public static string BamMatKhau(string matKhau, string muoi)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] h = sha.ComputeHash(Encoding.UTF8.GetBytes(muoi + matKhau));
            return BitConverter.ToString(h).Replace("-", "");
        }
    }

    public static bool LaAnhHopLe(FileUpload fu)
    {
        if (fu == null || !fu.HasFile) return false;
        string duoi = Path.GetExtension(fu.FileName).ToLowerInvariant();
        return Array.IndexOf(DuoiAnhChoPhep, duoi) >= 0
            && fu.PostedFile.ContentLength <= KICH_THUOC_ANH_TOI_DA;
    }

    /// <summary>Lưu ảnh vào thư mục AnhCC, trả về đường dẫn dạng ~/AnhCC/xxx.jpg</summary>
    public static string LuuAnh(FileUpload fu)
    {
        string duoi = Path.GetExtension(fu.FileName).ToLowerInvariant();
        string ten = Guid.NewGuid().ToString("N") + duoi;
        string thuMuc = HttpContext.Current.Server.MapPath("~/AnhCC/");
        if (!Directory.Exists(thuMuc)) Directory.CreateDirectory(thuMuc);
        fu.SaveAs(Path.Combine(thuMuc, ten));
        return "~/AnhCC/" + ten;
    }

    /// <summary>Kiểm tra HTML từ trình soạn thảo có nội dung thật (chữ hoặc ảnh) hay chỉ là thẻ rỗng.</summary>
    public static bool CoNoiDung(string html)
    {
        if (string.IsNullOrWhiteSpace(html)) return false;
        if (Regex.IsMatch(html, "<img", RegexOptions.IgnoreCase)) return true;
        string chu = Regex.Replace(html, "<[^>]*>", " ");
        chu = HttpUtility.HtmlDecode(chu).Replace('\u00A0', ' ');
        return chu.Trim().Length > 0;
    }
}
