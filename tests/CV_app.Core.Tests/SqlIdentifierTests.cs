using CV_app.Core;
using Xunit;

namespace CV_app.Core.Tests
{
    public class SqlIdentifierTests
    {
        [Fact]
        public void AcceptsOnlyLettersDigitsAndUnderscore()
        {
            Assert.True(SqlIdentifier.IsValid("pro_default"));
            Assert.True(SqlIdentifier.IsValid("产品_01"));
        }

        [Theory]
        [InlineData("")]
        [InlineData("pro; DROP TABLE app_ccd")]
        [InlineData("pro-default")]
        [InlineData("123pro")]
        public void RejectsUnsafeIdentifiers(string value)
        {
            Assert.False(SqlIdentifier.IsValid(value));
        }

        [Fact]
        public void QuotesValidatedIdentifier()
        {
            Assert.Equal("\"pro_default\"", SqlIdentifier.Quote("pro_default"));
        }
    }
}
