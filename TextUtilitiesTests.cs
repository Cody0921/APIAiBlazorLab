using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using ApiAiBlazorLab;

namespace ApiAiBlazorLab.Tests
{
    public class TextUtilitiesTests
    {
        [Fact]
        public void NormalizeFact_ReturnsDefault_WhenNull()
        {
            // Arrange
            string? input = null;

            // Act
            var result = TextUtilities.NormalizeFact(input);

            // Assert
            Assert.Equal("No fact available.", result);
        }

        [Fact]
        public void NormalizeFact_ReturnsDefault_WhenEmptyString()
        {
            // Arrange
            string input = "";

            // Act
            var result = TextUtilities.NormalizeFact(input);

            // Assert
            Assert.Equal("No fact available.", result);
        }

        [Fact]
        public void NormalizeFact_AddsPeriod_WhenMissing()
        {
            // Arrange
            string input = "This is a fact";

            // Act
            var result = TextUtilities.NormalizeFact(input);

            // Assert
            Assert.Equal("This is a fact.", result);
        }

        [Fact]
        public void NormalizeFact_KeepsExistingPeriod()
        {
            // Arrange
            string input = "Already has a period.";

            // Act
            var result = TextUtilities.NormalizeFact(input);

            // Assert
            Assert.Equal("Already has a period.", result);
        }

        [Fact]
        public void NormalizeFact_TrimsExtraWhitespace()
        {
            // Arrange
            string input = "   Fact with spaces   ";

            // Act
            var result = TextUtilities.NormalizeFact(input);

            // Assert
            Assert.Equal("Fact with spaces.", result);
        }
    }
}
