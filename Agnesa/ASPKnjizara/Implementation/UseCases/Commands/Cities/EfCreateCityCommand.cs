using Application.Commands.Cities;
using Application.DTO;
using ASPKnjizara.DataAccess;
using Domain;
using FluentValidation;
using Implementation.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Implementation.UseCases.Commands.Cities
{
    public class EfCreateCityCommand : EfUseCase, ICreateCityCommand
    {
        private readonly CityValidation _validator;

        public EfCreateCityCommand(ASPContext context, CityValidation validation)
            : base(context)
        {
            _validator = validation;
        }

        public string Id => "insert-city";

        public string Name => "Insert city";

        public void Execute(CityDTO data)
        {
            _validator.ValidateAndThrow(data);

            City city = new City();

            city.Name = data.Name;

            _context.Cities.Add(city);
            _context.SaveChanges();
        }
    }
}
