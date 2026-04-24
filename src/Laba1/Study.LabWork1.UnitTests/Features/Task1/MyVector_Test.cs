using System.Numerics;
using NUnit.Framework;
using Study.LabWork1.Features.Task1;

namespace Study.LabWork1.UnitTests.Features.Task1
{
    [TestFixture]
    internal class MyVectorTests
    {
        [Test]
        [TestCase(3, 4, "(3, 4)")]
        [TestCase(-2, 5, "(-2, 5)")]
        public void ToString_ReturnCorrectFormat(double x, double y, string expected)
        {
            var v = new MyVector(x, y);
            Assert.That(v.ToString(), Is.EqualTo(expected));
        }

        [Test]
        public void Constructor_SetsCoordinates()
        {
            var v = new MyVector(3, 4);
            Assert.Multiple(() =>
            {
                Assert.That(v.DirectionX, Is.EqualTo(3));
                Assert.That(v.DirectionY, Is.EqualTo(4));
            });
        }

        [Test]
        [TestCase(3, 4, 5)]
        [TestCase(0, 5, 5)]
        public void Length_CalculatedCorrectly(double x, double y, double expected)
        {
            var v = new MyVector(x, y);
            Assert.That(v.Length, Is.EqualTo(expected).Within(1e-10));
        }

        [Test]
        public void OperatorPlus_AddsVectors()
        {
            var v1 = new MyVector(1, 2);
            var v2 = new MyVector(3, 4);
            var result = v1 + v2;

            Assert.That(result.DirectionX, Is.EqualTo(4));
            Assert.That(result.DirectionY, Is.EqualTo(6));
        }

        [Test]
        public void OperatorMinus_SubtractsVectors()
        {
            var v1 = new MyVector(3, 4);
            var v2 = new MyVector(1, 2);
            var result = v1 - v2;

            Assert.That(result.DirectionX, Is.EqualTo(2));
            Assert.That(result.DirectionY, Is.EqualTo(2));
        }

        [Test]
        public void OperatorMultiply_DotProduct()
        {
            var v1 = new MyVector(1, 2);
            var v2 = new MyVector(3, 4);
            var result = v1 * v2;

            Assert.That(result, Is.EqualTo(11));
        }

        [Test]
        public void OperatorMultiply_ByScalar()
        {
            var v = new MyVector(2, 3);
            var result = v * 4;

            Assert.That(result.DirectionX, Is.EqualTo(8));
            Assert.That(result.DirectionY, Is.EqualTo(12));
        }

        [Test]
        public void OperatorEquals_ComparesVectors()
        {
            var v1 = new MyVector(1, 2);
            var v2 = new MyVector(1, 2);
            var v3 = new MyVector(3, 4);

            Assert.That(v1 == v2, Is.True);
            Assert.That(v1 == v3, Is.False);
        }
    }
}
