using Microsoft.AspNetCore.Mvc;                 // giữ lại
using Microsoft.EntityFrameworkCore;
using VuVietTan_231230897.Models;

namespace VuVietTan_231230897.ViewComponents
{
    public class NavBarViewComponent : ViewComponent
    {
        private readonly QlhangHoaContext _context;

        public NavBarViewComponent(QlhangHoaContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var loaiHang = await _context.LoaiHangs
                .OrderBy(l => l.TenLoai)
                .ToListAsync();

            return View(loaiHang);    
        }
    }
}