using Microsoft.AspNetCore.Mvc;
using VuVietTan_231230897.Models;
using Microsoft.EntityFrameworkCore;

namespace VuVietTan_231230897.ViewComponents
{
    public class ContentViewComponent : ViewComponent
    {
        private readonly QlhangHoaContext _context;

        public ContentViewComponent(QlhangHoaContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var data = await _context.HangHoas
                .Where(h => h.Gia > 100)
                .OrderBy(h => h.Gia)
                .Select(h => new HangHoa
                {
                    MaHang = h.MaHang,
                    TenHang = h.TenHang,
                    Gia = h.Gia,
                    Anh = h.Anh
                })
                .ToListAsync();

            return View(data); 
        }
    }
}
