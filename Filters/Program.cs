using Filters.Filters;
using Filters.Filters.Exception;
using Filters.Filters.MinimalAPIsFilters;
using Filters.Filters.Resource;
using Filters.Filters.Result;

namespace Filters
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers(options =>
            {
                //options.Filters.Add<TrackActionTimeFilter>();
                //options.Filters.Add<TenantValidationFilter>();
                //options.Filters.Add<ResultFilter>();
                //options.Filters.Add<GlobelExceptionFilter>();

            });
            var app = builder.Build();

            #region Filter Case01

            //app.MapGet("/minimalApi-product", () =>
            //{
            //    return new[] { "Product01", "Product02", "Product03" };

            //}).AddEndpointFilter<EnvelopeResultFilter>()
            //  .AddEndpointFilter<TrackTimeFilter>();

            //app.MapGet("/minimalApi-customer", () =>
            //{
            //    return new[] { "Omar [HR]", "Ali [Salse]", "Amr [Markting]" };

            //}).AddEndpointFilter<EnvelopeResultFilter>()
            //  .AddEndpointFilter<TrackTimeFilter>();


            //app.MapGet("/minimalApi-Order", () =>
            //{
            //    return new[] { "Order01", "Order01", "Order01" };

            //}).AddEndpointFilter<EnvelopeResultFilter>()
            //  .AddEndpointFilter<TrackTimeFilter>();
            #endregion

            #region Filter Case02

            var apiGroup = app.MapGroup("")
                              .AddEndpointFilter<EnvelopeResultFilter>()
                              .AddEndpointFilter<TrackTimeFilter>();

            apiGroup.MapGet("/product", () =>
            {
                return new[] { "Product01", "Product02", "Product03" };

            });

            apiGroup.MapGet("/customer", () =>
            {
                return new[] { "Omar [HR]", "Ali [Salse]", "Amr [Markting]" };

            });


            apiGroup.MapGet("/Order", () =>
            {
                return new[] { "Order01", "Order01", "Order01" };

            });
            #endregion


          

            app.MapControllers();

            app.Run();
        }
    }
}
