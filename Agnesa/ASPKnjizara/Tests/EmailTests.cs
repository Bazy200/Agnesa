using FluentAssertions;
using Implementation.Emails;
using Xunit;

namespace Tests
{
    public class EmailTests
    {
        [Fact]
        public void GetTemplateContent_Activation_SubstitutesFirstAndLastName()
        {
            var composer = new EmailTemplateComposer();

            var content = composer.GetTemplateContent(EmailTemplate.Activation, new
            {
                FirstName = "Marko",
                LastName = "Markovic"
            });

            content.Should().Contain("Marko");
            content.Should().Contain("Markovic");
            content.Should().Contain("Agnesa");
        }
    }
}
