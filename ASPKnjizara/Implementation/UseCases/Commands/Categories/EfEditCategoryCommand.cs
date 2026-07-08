using Application.Commands.Categories;
using Application.DTO;
using Application.Exceptions;
using ASPKnjizara.DataAccess;
using FluentValidation;
using Implementation.Validation;

namespace Implementation.UseCases.Commands.Categories
{
    public class EfEditCategoryCommand : EfUseCase, IEditCategoryCommand
    {
        private readonly EditCategoryValidation _validator;

        public EfEditCategoryCommand(ASPContext context, EditCategoryValidation validator) : base(context)
        {
            _validator = validator;
        }

        public string Id => "edit-category";

        public string Name => "Edit category";

        public void Execute(CategoryDTO data)
        {
            var category = _context.Categories.Find(data.Id);

            if (category == null)
            {
                throw new EntityNotFoundException("Category", data.Id);
            }

            _validator.ValidateAndThrow(data);

            category.Name = data.Name;

            _context.SaveChanges();
        }
    }
}
