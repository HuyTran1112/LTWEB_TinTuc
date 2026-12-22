using System.Configuration;

namespace BTL_WebTinTuc
{
    public class BasePage
    {
        public string Connection = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
    }
}