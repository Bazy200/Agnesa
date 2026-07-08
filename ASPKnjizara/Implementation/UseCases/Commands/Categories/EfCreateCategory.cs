using Application.Commands.Categories;
using Application.DTO;
using ASPKnjizara.DataAccess;
using Domain;
using FluentValidation;
using Implementation.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.UseCases.Commands.Categories
{
    public class EfCreateCategory : EfUseCase, ICreateCategory
    {
        private readonly CategoryValidation _validator;
        public EfCreateCategory(ASPContext context, CategoryValidation validation)
            : base(context)
        {
            _validator = validation;
        }

        public string Id => "insert-category";

        public string Name => "Insert category";

        public void Execute(CategoryDTO data)
        {
            _validator.ValidateAndThrow(data);

            Category category = new Category();

            category.Name = data.Name;

            _context.Categories.Add(category);
            _context.SaveChanges();


        }
    }
}
