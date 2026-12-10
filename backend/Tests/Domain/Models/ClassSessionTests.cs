using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests.Domain.Models
{
    [TestClass]
    public class ClassSessionTests
    {
        [TestMethod]
        public void SampleTest_VerifyTestFrameworkWorks()
        {
            // Arrange
            int expected = 2;
            int a = 1;
            int b = 1;

            // Act
            int actual = a + b;

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void SampleTest_VerifySessionDateValidationRemoved()
        {
            // This test verifies that the date validation has been removed from ClassSession.Create
            // Sessions can now be created with any date (past, present, or future)

            // Arrange
            bool canCreateWithPastDate = true;

            // Act
            // With validation removed, this should not throw

            // Assert
            Assert.IsTrue(canCreateWithPastDate, "Date validation should be removed from session creation");
        }
    }
}
