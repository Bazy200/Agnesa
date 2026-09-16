using Application.Commands.Categories;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using FluentValidation;
using Implementation.Validation;

namespace Implementation.UseCases.Commands.Categories
{
    public class EfDeleteCategoryCommand : EfUseCase, IDeleteCategoryCommand
    {
        private readonly DeleteCategoryValidation _validator;

        public EfDeleteCategoryCommand(ASPContext context, DeleteCategoryValidation validator) : base(context)
        {
            _validator = validator;
        }

        public string Id => "delete-category";

        public string Name => "Delete category";

        public void Execute(int data)
        {
            var category = _context.Categories.Find(data);

            if (category == null)
            {
                throw new EntityNotFoundException("Category", data);
            }

            _validator.ValidateAndThrow(data);

            _context.Categories.Remove(category);
            _context.SaveChanges();
        }
    }
}
