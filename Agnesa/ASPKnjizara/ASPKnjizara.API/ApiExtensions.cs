using Application;
using Application.Commands;
using Application.Commands.Authors;
using Application.Commands.Books;
using Application.Commands.Cart;
using Application.Commands.Categories;
using Application.Commands.Cities;
using Application.Commands.DiscountNames;
using Application.Commands.Discounts;
using Application.Commands.Publishers;
using Application.Commands.Orders;
using Application.Commands.Ratings;
using Application.Commands.Users;
using Application.Emails;
using Application.Queries.Author;
using Application.Queries.Book;
using Application.Queries.Cart;
using Application.Queries.Category;
using Application.Queries.City;
using Application.Queries.Discount;
using Application.Queries.DiscountName;
using Application.Queries.Orders;
using Application.Queries.Publisher;
using Application.Queries.Status;
using Application.Queries.User;
using ASPKnjizara.API.ExceptionLogging;
using ASPKnjizara.API.JWT;
using ASPKnjizara.DataAccess;
using Implementation;
using Implementation.Emails;
using Implementation.UseCases.Commands.Authors;
using Implementation.UseCases.Commands.Orders;
using Implementation.UseCases.Commands.Books;
using Implementation.UseCases.Commands.Cart;
using Implementation.UseCases.Commands.Categories;
using Implementation.UseCases.Commands.Cities;
using Implementation.UseCases.Commands.DiscountNames;
using Implementation.UseCases.Commands.Discounts;
using Implementation.UseCases.Commands.Publishers;
using Implementation.UseCases.Commands.Ratings;
using Implementation.UseCases.Commands.Users;
using Implementation.UseCases.Queries.Author;
using Implementation.UseCases.Queries.Book;
using Implementation.UseCases.Queries.Cart;
using Implementation.UseCases.Queries.Category;
using Implementation.UseCases.Queries.City;
using Implementation.UseCases.Queries.Discount;
using Implementation.UseCases.Queries.DiscountName;
using Implementation.UseCases.Queries.Orders;
using Implementation.UseCases.Queries.Publisher;
using Implementation.UseCases.Queries.Status;
using Implementation.UseCases.Queries.User;
using Implementation.Validation;
using System.IdentityModel.Tokens.Jwt;
using Application.Commands.AuditLog;
using Application.Commands.Discounts;
using Application.Queries.AuthLog;
using Application.Queries.Discount;
using Implementation.UseCases.Commands.AuditLog;
using Implementation.UseCases.Queries.AuditLog;

namespace ASPKnjizara.API
{
    public static class ApiExtensions
    {
        public static bool IsLocal(this IWebHostEnvironment env)
        {
            return env.EnvironmentName == "Development";
        }

        public static void SetupApplication(this IServiceCollection services, AppSettings settings)
        {
            services.AddSingleton(settings);
            services.AddTransient(x => new ASPContext(settings.ConnString));
            services.AddTransient<IExceptionLogger, ConsoleExceptionLogger>();
            services.AddTransient<IGetPublishersQuery, EfGetPublishersQuery>();
            services.AddTransient<RegsiterValidation>();
            services.AddTransient<IRegisterUserCommand, EfRegisterUserCommand>();
            services.AddTransient<IGetBooksQuery, EfGetBooksQuery>();
            services.AddTransient<IGetSingleBookQuery, EfGetSingleBookQuery>();
            services.AddTransient<ICreateCategory, EfCreateCategory>();
            services.AddTransient<CategoryValidation>();
            services.AddTransient<EditCategoryValidation>();
            services.AddTransient<DeleteCategoryValidation>();
            services.AddTransient<IEditCategoryCommand, EfEditCategoryCommand>();
            services.AddTransient<IDeleteCategoryCommand, EfDeleteCategoryCommand>();
            services.AddTransient<IGetCategoryByIdQuery, EfGetCategoryByIdQuery>();
            services.AddTransient<CityValidation>();
            services.AddTransient<ICreateCityCommand, EfCreateCityCommand>();
            services.AddTransient<IGetCitiesQuery, EfGetCitiesQuery>();
            services.AddTransient<DiscountNameValidation>();
            services.AddTransient<ICreateDiscountNameCommand, EfCreateDiscountNameCommand>();
            services.AddTransient<PublisherValidation>();
            services.AddTransient<ICreatePublisherCommand, EfCreatePublisherCommand>();
            services.AddTransient<EditPublisherValidation>();
            services.AddTransient<DeletePublisherValidation>();
            services.AddTransient<IEditPublisherCommand, EfEditPublisherCommand>();
            services.AddTransient<IDeletePublisherCommand, EfDeletePublisherCommand>();
            services.AddTransient<IGetPublisherByIdQuery, EfGetPublisherByIdQuery>();
            services.AddTransient<BookValidation>();
            services.AddTransient<EditBookValidation>();
            services.AddTransient<ICreateBookCommand, EfCreateBookCommand>();
            services.AddTransient<IEditBookCommand, EfEditBookCommand>();
            services.AddTransient<ICreateRatingCommand, EfCreateRatingCommand>();
            services.AddTransient<IGetBookRatingsQuery, EfGetBookRatingsQuery>();
            services.AddTransient<IApplicationUser, UnauthorizedUser>();
            services.AddTransient<IGetDiscountNamesQuery, EfGetDiscountNamesQuery>();
            services.AddTransient<IGetDiscountsQuery, EfGetDiscountsQuery>(); 
            services.AddTransient<DiscountValidation>();
            services.AddTransient<ICreateDiscountCommand, EfCreateDiscountCommand>();
            services.AddTransient<IDeleteDiscountCommand, EfDeleteDiscountCommand>();
            services.AddTransient<EditDiscountValidation>();
            services.AddTransient<IEditDiscountCommand, EfEditDiscountCommand>();
            services.AddTransient<IGetDiscountByIdQuery, EfGetDiscountByIdQuery>();
            services.AddTransient<IGetCategoriesQuery, EfGetCategoriesQuery>();
            services.AddTransient<IGetAuthorsQuery, EfGetAuthorsQuery>();
            services.AddTransient<IGetSingleAuthorQuery, EfGetSingleAuthorQuery>();
            services.AddTransient<AuthorValidation>();
            services.AddTransient<EditAuthorValidation>();
            services.AddTransient<DeleteAuthorValidation>();
            services.AddTransient<ICreateAuthorCommand, EfCreateAuthorCommand>();
            services.AddTransient<IEditAuthorCommand, EfEditAuthorCommand>();
            services.AddTransient<IDeleteAuthorCommand, EfDeleteAuthorCommand>();
            services.AddTransient<IGetOrdersQuery, EfGetOrdersQuery>();
            services.AddTransient<EditOrderValidation>();
            services.AddTransient<IEditOrderCommand, EfEditOrderCommand>();
            services.AddTransient<AddToCartValidation>();
            services.AddTransient<IGetCartQuery, EfGetCartQuery>();
            services.AddTransient<IAddToCartCommand, EfAddToCartCommand>();
            services.AddTransient<IRemoveFromCartCommand, EfRemoveFromCartCommand>();
            services.AddTransient<IClearCartCommand, EfClearCartCommand>();
            services.AddTransient<IUpdateCartQuantityCommand, EfUpdateCartQuantityCommand>();
            services.AddTransient<ICreateOrderCommand, EfCreateOrderCommand>();
            services.AddTransient<IGetUsersQuery,EfGetUsersQuery>();
            services.AddTransient<IGetCurrentUserQuery, EfGetCurrentUserQuery>();
            services.AddTransient<IGetMyOrdersQuery, EfGetMyOrdersQuery>();
            services.AddTransient<IGetStatusQuery, EfGetStatusQuery>();
            services.AddTransient<IGetAuditLogQuery, EfGetAuditLogQuery>();
            services.AddTransient<IDeleteAuditLogCommand, EfDeleteAuditLogCommand>();
            services.AddTransient<IDeleteBookCommand, EfDeleteBookCommand>();
            
            services.AddSingleton<IEmailSender, SmtpEmailSender>(x =>
            {
              return new SmtpEmailSender(settings.EmailSettings.Email, settings.EmailSettings.AppPassword);
            });
            services.AddTransient<EmailTemplateComposer>();
            services.AddTransient<IActivateAccountCommand, EfActivateAccountCommand>();
            services.AddTransient<UseCaseHandler>();
            services.AddTransient<JwtHandler>();

            services.AddTransient<IApplicationUser>(container =>
            {
                var accessor = container.GetService<IHttpContextAccessor>(); //service locator

                if (accessor.HttpContext == null)
                {
                    return new UnauthorizedUser();
                }

                if (!accessor.HttpContext.Request.Headers.ContainsKey("Authorization"))
                {
                    return new UnauthorizedUser();
                }

                var header = accessor.HttpContext.Request.Headers.Authorization; //Bearer token
                var headerParts = header.ToString().Split(" ");

                if (headerParts.Count() != 2 || headerParts[0] != "Bearer")
                {
                    return new UnauthorizedUser();
                }

                var token = headerParts[1];

                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

                var roleId = int.Parse(jwtToken.Claims.FirstOrDefault(x => x.Type == "RoleId").Value);
                var dbContext = container.GetRequiredService<ASPContext>();
                var allowedUseCases = dbContext.RoleUseCases
                    .Where(x => x.RoleId == roleId)
                    .Select(x => x.UseCaseId)
                    .ToList();

                return new JwtUser
                {
                    Id = int.Parse(jwtToken.Claims.FirstOrDefault(x => x.Type == "Id").Value),
                    Email = jwtToken.Claims.FirstOrDefault(x => x.Type == "Email").Value,
                    AllowedUseCases = allowedUseCases
                };
            });


        }
    }
}
