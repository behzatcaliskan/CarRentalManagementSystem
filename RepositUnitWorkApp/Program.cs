using Serilog;
using Microsoft.EntityFrameworkCore;
using RepositUnitWorkApp.Data.Repository;
using RepositUnitWorkApp.Data.Repository.IRepository;
using RepositUnitWorkApp.Model;

var builder = WebApplication.CreateBuilder(args);

// Serilog yapılandırmasını appsettings.json dosyasından oku
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

// .NET Core log mekanizmasını Serilog ile değiştir
builder.Host.UseSerilog();

// MVC servisleri
builder.Services.AddControllersWithViews();

builder.Services.AddMemoryCache();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// DbContext bağlantısı
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Repository ve UnitOfWork DI kayıtları
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Admin/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSerilogRequestLogging();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");


// GÜVENLİ ÖRNEK VERİ EKLEME ALANI
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Burada db.Database.Migrate(); KULLANMIYORUZ.
    // Çünkü IsAvailable kolonu SQL'de zaten oluştuğu için tekrar eklemeye çalışıp hata verebilir.

    // 1. Araç tipleri yoksa ekle
    if (!db.VehicleTypes.Any())
    {
        db.VehicleTypes.AddRange(
            new VehicleType
            {
                TypeName = "Sedan",
                Explanation = "Binek otomobil tipi"
            },
            new VehicleType
            {
                TypeName = "SUV",
                Explanation = "Geniş aile aracı"
            },
            new VehicleType
            {
                TypeName = "Hatchback",
                Explanation = "Şehir içi kullanıma uygun araç"
            },
            new VehicleType
            {
                TypeName = "Ticari",
                Explanation = "Yük ve iş amaçlı kullanılan araç"
            }
        );

        db.SaveChanges();
    }

    var sedanId = db.VehicleTypes.First(x => x.TypeName == "Sedan").Id;
    var suvId = db.VehicleTypes.First(x => x.TypeName == "SUV").Id;
    var hatchbackId = db.VehicleTypes.First(x => x.TypeName == "Hatchback").Id;
    var ticariId = db.VehicleTypes.First(x => x.TypeName == "Ticari").Id;

    // 2. Araçları garanti ekle
    if (!db.Vehicles.Any(x => x.Barcode == "BMW001"))
    {
        db.Vehicles.Add(new Vehicle
        {
            VehicleName = "BMW 320i",
            Gear = "Otomatik",
            EnginePower = "170 HP",
            Barcode = "BMW001",
            Price = 2500,
            Photo = "/img/vehicles/default-car.svg",
            VehicleTypeId = sedanId,
            IsAvailable = true
        });
    }

    if (!db.Vehicles.Any(x => x.Barcode == "MRC001"))
    {
        db.Vehicles.Add(new Vehicle
        {
            VehicleName = "Mercedes C200",
            Gear = "Otomatik",
            EnginePower = "184 HP",
            Barcode = "MRC001",
            Price = 3000,
            Photo = "/img/vehicles/default-car.svg",
            VehicleTypeId = sedanId,
            IsAvailable = true
        });
    }

    if (!db.Vehicles.Any(x => x.Barcode == "VWG001"))
    {
        db.Vehicles.Add(new Vehicle
        {
            VehicleName = "Volkswagen Golf",
            Gear = "Manuel",
            EnginePower = "110 HP",
            Barcode = "VWG001",
            Price = 1500,
            Photo = "/img/vehicles/default-car.svg",
            VehicleTypeId = hatchbackId,
            IsAvailable = true
        });
    }

    if (!db.Vehicles.Any(x => x.Barcode == "TYT001"))
    {
        db.Vehicles.Add(new Vehicle
        {
            VehicleName = "Toyota Corolla",
            Gear = "Otomatik",
            EnginePower = "132 HP",
            Barcode = "TYT001",
            Price = 1800,
            Photo = "/img/vehicles/default-car.svg",
            VehicleTypeId = sedanId,
            IsAvailable = true
        });
    }

    if (!db.Vehicles.Any(x => x.Barcode == "HYU001"))
    {
        db.Vehicles.Add(new Vehicle
        {
            VehicleName = "Hyundai Tucson",
            Gear = "Otomatik",
            EnginePower = "136 HP",
            Barcode = "HYU001",
            Price = 2700,
            Photo = "/img/vehicles/default-car.svg",
            VehicleTypeId = suvId,
            IsAvailable = true
        });
    }

    if (!db.Vehicles.Any(x => x.Barcode == "FRD001"))
    {
        db.Vehicles.Add(new Vehicle
        {
            VehicleName = "Ford Transit",
            Gear = "Manuel",
            EnginePower = "130 HP",
            Barcode = "FRD001",
            Price = 2200,
            Photo = "/img/vehicles/default-car.svg",
            VehicleTypeId = ticariId,
            IsAvailable = false
        });
    }

    db.SaveChanges();

    // 3. Mevcut araçların bozuk fotoğraf yollarını düzelt
    foreach (var vehicle in db.Vehicles)
    {
        if (string.IsNullOrWhiteSpace(vehicle.Photo) ||
            vehicle.Photo.Contains(".jpg") ||
            vehicle.Photo.Contains(".jpeg") ||
            vehicle.Photo.Contains(".png"))
        {
            vehicle.Photo = "/img/vehicles/default-car.svg";
        }

        vehicle.IsAvailable = true;
    }

    var fordTransit = db.Vehicles.FirstOrDefault(x => x.Barcode == "FRD001");
    if (fordTransit != null)
    {
        fordTransit.IsAvailable = false;
    }

    db.SaveChanges();

    // 4. Admin kullanıcı yoksa ekle
    if (!db.Users.Any(x => x.Email == "admin@gmail.com"))
    {
        db.Users.Add(new AppUser
        {
            FullName = "Admin Kullanıcı",
            Email = "admin@gmail.com",
            Password = "123456",
            Role = "Admin",
            CreatedDate = DateTime.Now
        });

        db.SaveChanges();
    }

    // 5. Normal kullanıcı yoksa ekle
    var normalUser = db.Users.FirstOrDefault(x => x.Email == "user@gmail.com");

    if (normalUser == null)
    {
        normalUser = new AppUser
        {
            FullName = "Normal Kullanıcı",
            Email = "user@gmail.com",
            Password = "123456",
            Role = "User",
            CreatedDate = DateTime.Now
        };

        db.Users.Add(normalUser);
        db.SaveChanges();
    }

    // 6. Kiralama örnekleri yoksa ekle
    if (!db.Rentals.Any())
    {
        var bmw = db.Vehicles.FirstOrDefault(x => x.Barcode == "BMW001");
        var mercedes = db.Vehicles.FirstOrDefault(x => x.Barcode == "MRC001");
        var hyundai = db.Vehicles.FirstOrDefault(x => x.Barcode == "HYU001");

        if (bmw != null && mercedes != null && hyundai != null)
        {
            db.Rentals.AddRange(
                new Rental
                {
                    StartDate = DateTime.Now.AddDays(-5),
                    EndDate = DateTime.Now.AddDays(-3),
                    TotalPrice = 5000,
                    Status = "Tamamlandı",
                    CreatedDate = DateTime.Now,
                    VehicleId = bmw.Id,
                    AppUserId = normalUser.Id
                },
                new Rental
                {
                    StartDate = DateTime.Now.AddDays(-2),
                    EndDate = DateTime.Now.AddDays(1),
                    TotalPrice = 9000,
                    Status = "Onaylandı",
                    CreatedDate = DateTime.Now,
                    VehicleId = mercedes.Id,
                    AppUserId = normalUser.Id
                },
                new Rental
                {
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(2),
                    TotalPrice = 5400,
                    Status = "Beklemede",
                    CreatedDate = DateTime.Now,
                    VehicleId = hyundai.Id,
                    AppUserId = normalUser.Id
                }
            );

            db.SaveChanges();
        }
    }

    // 7. Mesaj örnekleri yoksa ekle
    if (!db.Messages.Any())
    {
        db.Messages.AddRange(
            new Message
            {
                FullName = "Ali Yılmaz",
                Email = "ali@gmail.com",
                Subject = "Araç kiralama hakkında",
                Content = "BMW 320i aracını 3 gün kiralamak istiyorum.",
                IsRead = false,
                CreatedDate = DateTime.Now,
                AppUserId = normalUser.Id
            },
            new Message
            {
                FullName = "Ayşe Demir",
                Email = "ayse@gmail.com",
                Subject = "Fiyat bilgisi",
                Content = "SUV araçlar için haftalık kiralama fiyatı nedir?",
                IsRead = false,
                CreatedDate = DateTime.Now,
                AppUserId = normalUser.Id
            },
            new Message
            {
                FullName = "Mehmet Kaya",
                Email = "mehmet@gmail.com",
                Subject = "Teslimat sorusu",
                Content = "Aracı farklı lokasyonda teslim edebilir miyim?",
                IsRead = true,
                CreatedDate = DateTime.Now,
                AppUserId = null
            }
        );

        db.SaveChanges();
    }

    // 8. Log örnekleri yoksa ekle
    if (!db.ActivityLogs.Any())
    {
        db.ActivityLogs.AddRange(
            new ActivityLog
            {
                UserFullName = "Admin Kullanıcı",
                UserEmail = "admin@gmail.com",
                Role = "Admin",
                Process = "Sistem Girişi",
                Description = "Admin sisteme giriş yaptı.",
                ControllerName = "Account",
                ActionName = "Login",
                CreatedDate = DateTime.Now
            },
            new ActivityLog
            {
                UserFullName = "Admin Kullanıcı",
                UserEmail = "admin@gmail.com",
                Role = "Admin",
                Process = "Araç Listeleme",
                Description = "Araç listesi görüntülendi.",
                ControllerName = "Vehicle",
                ActionName = "Index",
                CreatedDate = DateTime.Now
            },
            new ActivityLog
            {
                UserFullName = "Admin Kullanıcı",
                UserEmail = "admin@gmail.com",
                Role = "Admin",
                Process = "Rapor Görüntüleme",
                Description = "Admin raporlama sayfasını açtı.",
                ControllerName = "Report",
                ActionName = "Index",
                CreatedDate = DateTime.Now
            },
            new ActivityLog
            {
                UserFullName = "Admin Kullanıcı",
                UserEmail = "admin@gmail.com",
                Role = "Admin",
                Process = "Excel Rapor",
                Description = "Kiralama raporu Excel olarak indirildi.",
                ControllerName = "Report",
                ActionName = "ExportRentalsToExcel",
                CreatedDate = DateTime.Now
            }
        );

        db.SaveChanges();
    }
}

app.Run();