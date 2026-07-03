using Microsoft.AspNetCore.Mvc;
using ClosedXML.Excel;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using RepositUnitWorkApp.Data.Repository.IRepository;
using RepositUnitWorkApp.Model.ViewModels;

namespace RepositUnitWorkApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ReportController : AdminBaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ReportController> _logger;

        public ReportController(IUnitOfWork unitOfWork, ILogger<ReportController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var vehicles = _unitOfWork.Vehicle.GetAll(includeProperties: "VehicleType");
            var rentals = _unitOfWork.Rental.GetAll(includeProperties: "Vehicle,AppUser");

            AdminReportViewModel model = new AdminReportViewModel
            {
                AvailableVehicles = vehicles
                    .Where(x => x.IsAvailable)
                    .ToList(),

                RecentRentals = rentals
                    .OrderByDescending(x => x.CreatedDate)
                    .Take(10)
                    .ToList(),

                VehicleTypeReports = vehicles
                    .GroupBy(x => x.VehicleType!.TypeName)
                    .Select(x => new VehicleTypeReportItem
                    {
                        VehicleTypeName = x.Key,
                        VehicleCount = x.Count()
                    })
                    .ToList(),

                UserRentalReports = rentals
                    .GroupBy(x => x.AppUser!.FullName)
                    .Select(x => new UserRentalReportItem
                    {
                        FullName = x.Key,
                        RentalCount = x.Count(),
                        TotalPrice = x.Sum(y => y.TotalPrice)
                    })
                    .ToList(),

                VehicleIncomeReports = rentals
                    .GroupBy(x => x.Vehicle!.VehicleName)
                    .Select(x => new VehicleIncomeReportItem
                    {
                        VehicleName = x.Key,
                        RentalCount = x.Count(),
                        TotalIncome = x.Sum(y => y.TotalPrice)
                    })
                    .ToList()
            };

            _logger.LogInformation("Admin raporlama sayfası açıldı.");

            return View(model);
        }

        public IActionResult ExportRentalsToExcel()
        {
            var rentals = _unitOfWork.Rental
                .GetAll(includeProperties: "Vehicle,AppUser")
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            using XLWorkbook workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("Kiralama Raporu");

            worksheet.Cell(1, 1).Value = "Kiralama ID";
            worksheet.Cell(1, 2).Value = "Araç";
            worksheet.Cell(1, 3).Value = "Kullanıcı";
            worksheet.Cell(1, 4).Value = "Başlangıç Tarihi";
            worksheet.Cell(1, 5).Value = "Bitiş Tarihi";
            worksheet.Cell(1, 6).Value = "Durum";
            worksheet.Cell(1, 7).Value = "Toplam Fiyat";
            worksheet.Cell(1, 8).Value = "Oluşturulma Tarihi";

            var headerRange = worksheet.Range("A1:H1");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

            int row = 2;

            foreach (var rental in rentals)
            {
                worksheet.Cell(row, 1).Value = rental.Id;
                worksheet.Cell(row, 2).Value = rental.Vehicle?.VehicleName ?? "-";
                worksheet.Cell(row, 3).Value = rental.AppUser?.FullName ?? "-";
                worksheet.Cell(row, 4).Value = rental.StartDate.ToString("dd.MM.yyyy");
                worksheet.Cell(row, 5).Value = rental.EndDate.ToString("dd.MM.yyyy");
                worksheet.Cell(row, 6).Value = rental.Status;
                worksheet.Cell(row, 7).Value = rental.TotalPrice;
                worksheet.Cell(row, 8).Value = rental.CreatedDate.ToString("dd.MM.yyyy HH:mm");

                row++;
            }

            worksheet.Columns().AdjustToContents();

            using MemoryStream stream = new MemoryStream();
            workbook.SaveAs(stream);

            string fileName = $"Kiralama_Raporu_{DateTime.Now:yyyyMMddHHmm}.xlsx";

            _logger.LogInformation("Kiralama raporu Excel olarak indirildi. Toplam kayıt: {Count}", rentals.Count);

            AddLog(
                _unitOfWork,
                "Excel Rapor İndirildi",
                $"Kiralama raporu Excel olarak indirildi. Toplam kayıt: {rentals.Count}"
            );

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }

        public IActionResult ExportVehiclesToExcel()
        {
            var vehicles = _unitOfWork.Vehicle
                .GetAll(includeProperties: "VehicleType")
                .OrderBy(x => x.VehicleName)
                .ToList();

            using XLWorkbook workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("Araç Raporu");

            worksheet.Cell(1, 1).Value = "Araç ID";
            worksheet.Cell(1, 2).Value = "Araç Adı";
            worksheet.Cell(1, 3).Value = "Araç Tipi";
            worksheet.Cell(1, 4).Value = "Vites";
            worksheet.Cell(1, 5).Value = "Motor Gücü";
            worksheet.Cell(1, 6).Value = "Barkod";
            worksheet.Cell(1, 7).Value = "Günlük Fiyat";
            worksheet.Cell(1, 8).Value = "Müsaitlik";

            var headerRange = worksheet.Range("A1:H1");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

            int row = 2;

            foreach (var vehicle in vehicles)
            {
                worksheet.Cell(row, 1).Value = vehicle.Id;
                worksheet.Cell(row, 2).Value = vehicle.VehicleName;
                worksheet.Cell(row, 3).Value = vehicle.VehicleType?.TypeName ?? "-";
                worksheet.Cell(row, 4).Value = vehicle.Gear;
                worksheet.Cell(row, 5).Value = vehicle.EnginePower;
                worksheet.Cell(row, 6).Value = vehicle.Barcode;
                worksheet.Cell(row, 7).Value = vehicle.Price;
                worksheet.Cell(row, 8).Value = vehicle.IsAvailable ? "Müsait" : "Müsait Değil";

                row++;
            }

            worksheet.Columns().AdjustToContents();

            using MemoryStream stream = new MemoryStream();
            workbook.SaveAs(stream);

            string fileName = $"Arac_Raporu_{DateTime.Now:yyyyMMddHHmm}.xlsx";

            _logger.LogInformation("Araç raporu Excel olarak indirildi. Toplam kayıt: {Count}", vehicles.Count);

            AddLog(
                _unitOfWork,
                "Excel Rapor İndirildi",
                $"Araç raporu Excel olarak indirildi. Toplam kayıt: {vehicles.Count}"
            );

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }

        public IActionResult ExportRentalsToPdf()
        {
            var rentals = _unitOfWork.Rental
                .GetAll(includeProperties: "Vehicle,AppUser")
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            PdfDocument document = new PdfDocument();
            document.Info.Title = "Kiralama Raporu";

            PdfPage page = document.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;
            page.Orientation = PdfSharpCore.PageOrientation.Landscape;

            XGraphics gfx = XGraphics.FromPdfPage(page);

            XFont titleFont = new XFont("Arial", 18, XFontStyle.Bold);
            XFont headerFont = new XFont("Arial", 10, XFontStyle.Bold);
            XFont normalFont = new XFont("Arial", 9, XFontStyle.Regular);

            double y = 40;

            gfx.DrawString("Kiralama Raporu", titleFont, XBrushes.Black, new XRect(0, y, page.Width, 30), XStringFormats.TopCenter);

            y += 50;

            gfx.DrawString("ID", headerFont, XBrushes.Black, 30, y);
            gfx.DrawString("Araç", headerFont, XBrushes.Black, 70, y);
            gfx.DrawString("Kullanıcı", headerFont, XBrushes.Black, 210, y);
            gfx.DrawString("Başlangıç", headerFont, XBrushes.Black, 370, y);
            gfx.DrawString("Bitiş", headerFont, XBrushes.Black, 470, y);
            gfx.DrawString("Durum", headerFont, XBrushes.Black, 570, y);
            gfx.DrawString("Tutar", headerFont, XBrushes.Black, 680, y);

            y += 20;

            foreach (var rental in rentals)
            {
                if (y > page.Height - 50)
                {
                    page = document.AddPage();
                    page.Size = PdfSharpCore.PageSize.A4;
                    page.Orientation = PdfSharpCore.PageOrientation.Landscape;
                    gfx = XGraphics.FromPdfPage(page);
                    y = 40;
                }

                gfx.DrawString(rental.Id.ToString(), normalFont, XBrushes.Black, 30, y);
                gfx.DrawString(rental.Vehicle?.VehicleName ?? "-", normalFont, XBrushes.Black, 70, y);
                gfx.DrawString(rental.AppUser?.FullName ?? "-", normalFont, XBrushes.Black, 210, y);
                gfx.DrawString(rental.StartDate.ToString("dd.MM.yyyy"), normalFont, XBrushes.Black, 370, y);
                gfx.DrawString(rental.EndDate.ToString("dd.MM.yyyy"), normalFont, XBrushes.Black, 470, y);
                gfx.DrawString(rental.Status, normalFont, XBrushes.Black, 570, y);
                gfx.DrawString($"{rental.TotalPrice} TL", normalFont, XBrushes.Black, 680, y);

                y += 20;
            }

            using MemoryStream stream = new MemoryStream();
            document.Save(stream, false);

            string fileName = $"Kiralama_Raporu_{DateTime.Now:yyyyMMddHHmm}.pdf";

            _logger.LogInformation("Kiralama raporu PDF olarak indirildi. Toplam kayıt: {Count}", rentals.Count);

            AddLog(
                _unitOfWork,
                "PDF Rapor İndirildi",
                $"Kiralama raporu PDF olarak indirildi. Toplam kayıt: {rentals.Count}"
            );

            return File(stream.ToArray(), "application/pdf", fileName);
        }

        public IActionResult ExportVehiclesToPdf()
        {
            var vehicles = _unitOfWork.Vehicle
                .GetAll(includeProperties: "VehicleType")
                .OrderBy(x => x.VehicleName)
                .ToList();

            PdfDocument document = new PdfDocument();
            document.Info.Title = "Araç Raporu";

            PdfPage page = document.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;
            page.Orientation = PdfSharpCore.PageOrientation.Landscape;

            XGraphics gfx = XGraphics.FromPdfPage(page);

            XFont titleFont = new XFont("Arial", 18, XFontStyle.Bold);
            XFont headerFont = new XFont("Arial", 10, XFontStyle.Bold);
            XFont normalFont = new XFont("Arial", 9, XFontStyle.Regular);

            double y = 40;

            gfx.DrawString("Araç Raporu", titleFont, XBrushes.Black, new XRect(0, y, page.Width, 30), XStringFormats.TopCenter);

            y += 50;

            gfx.DrawString("ID", headerFont, XBrushes.Black, 30, y);
            gfx.DrawString("Araç", headerFont, XBrushes.Black, 70, y);
            gfx.DrawString("Tip", headerFont, XBrushes.Black, 230, y);
            gfx.DrawString("Vites", headerFont, XBrushes.Black, 330, y);
            gfx.DrawString("Motor", headerFont, XBrushes.Black, 430, y);
            gfx.DrawString("Fiyat", headerFont, XBrushes.Black, 540, y);
            gfx.DrawString("Durum", headerFont, XBrushes.Black, 630, y);

            y += 20;

            foreach (var vehicle in vehicles)
            {
                if (y > page.Height - 50)
                {
                    page = document.AddPage();
                    page.Size = PdfSharpCore.PageSize.A4;
                    page.Orientation = PdfSharpCore.PageOrientation.Landscape;
                    gfx = XGraphics.FromPdfPage(page);
                    y = 40;
                }

                gfx.DrawString(vehicle.Id.ToString(), normalFont, XBrushes.Black, 30, y);
                gfx.DrawString(vehicle.VehicleName, normalFont, XBrushes.Black, 70, y);
                gfx.DrawString(vehicle.VehicleType?.TypeName ?? "-", normalFont, XBrushes.Black, 230, y);
                gfx.DrawString(vehicle.Gear, normalFont, XBrushes.Black, 330, y);
                gfx.DrawString(vehicle.EnginePower, normalFont, XBrushes.Black, 430, y);
                gfx.DrawString($"{vehicle.Price} TL", normalFont, XBrushes.Black, 540, y);
                gfx.DrawString(vehicle.IsAvailable ? "Müsait" : "Müsait Değil", normalFont, XBrushes.Black, 630, y);

                y += 20;
            }

            using MemoryStream stream = new MemoryStream();
            document.Save(stream, false);

            string fileName = $"Arac_Raporu_{DateTime.Now:yyyyMMddHHmm}.pdf";

            _logger.LogInformation("Araç raporu PDF olarak indirildi. Toplam kayıt: {Count}", vehicles.Count);

            AddLog(
                _unitOfWork,
                "PDF Rapor İndirildi",
                $"Araç raporu PDF olarak indirildi. Toplam kayıt: {vehicles.Count}"
            );

            return File(stream.ToArray(), "application/pdf", fileName);
        }
    }
}