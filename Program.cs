using WebApplication1.Middleware;

namespace WebApplication1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseMiddleware<CustomMiddleware>();

            app.Use(async (context, next) =>
            {
                Console.WriteLine($"1st middleware Request: {context.Request.Path}");
                await next(context);
                Console.WriteLine("Response sent.");
            });

            app.Use(async (context, next) =>
            {
                Console.WriteLine($"2nd middleware Request: {context.Request.Path}");
                await next(context);
                Console.WriteLine("Response sent.");
            });

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
