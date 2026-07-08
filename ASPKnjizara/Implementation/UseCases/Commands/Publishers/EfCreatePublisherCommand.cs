using Application.Commands.Publishers;
using Application.DTO;
using ASPKnjizara.DataAccess;
using Domain;
using FluentValidation;
using Implementation.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.UseCases.Commands.Publishers
{
    public class EfCreatePublisherCommand : EfUseCase, ICreatePublisherCommand
    {
        private readonly PublisherValidation _validator;

        public EfCreatePublisherCommand(ASPContext context, PublisherValidation validation)
            : base(context)
        {
            _validator = validation;
        }

        public string Id => "insert-publisher";

        public string Name => "Insert publisher";

        public void Execute(CreatePublisherDTO data)
        {
            _validator.ValidateAndThrow(data);

            Publisher publisher = new Publisher();

            publisher.Name = data.Name;

            _context.Publishers.Add(publisher);
            _context.SaveChanges();
        }
    }
}
