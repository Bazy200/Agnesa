using Application.Commands.DiscountNames;
using Application.DTO;
using ASPKnjizara.DataAccess;
using Domain;
using FluentValidation;
using Implementation.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.UseCases.Commands.DiscountNames
{
    public class EfCreateDiscountNameCommand : EfUseCase, ICreateDiscountNameCommand
    {
        private readonly DiscountNameValidation _validator;

        public EfCreateDiscountNameCommand(ASPContext context, DiscountNameValidation validation)
            : base(context)
        {
            _validator = validation;
        }

        public string Id => "insert-discount-name";

        public string Name => "Insert discount name";

        public void Execute(DiscountNameDTO data)
        {
            _validator.ValidateAndThrow(data);

            DiscountName discountName = new DiscountName();

            discountName.Name = data.Name;

            _context.DiscountNames.Add(discountName);
            _context.SaveChanges();
        }
    }
}
