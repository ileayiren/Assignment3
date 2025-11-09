using Tut2_s29914;

namespace Tut2_s29914_Tests
{
    public class Tests
    {
        private readonly IShape sphere = new Sphere(5);

        [Test]
        public void TestSphereCalculateArea()
        {
            Assert.That(sphere.CalculateArea(), Is.EqualTo(314.159).Within(0.001));
        }

        [Test]
        public void TestSphereCalculateVolume()
        {
            Assert.That(sphere.CalculateVolume(), Is.EqualTo(523.598).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateArea()
        {
            var cylinder = new Cylinder(3, 7);
            double expected = 2 * Math.PI * 3 * (3 + 7);
            Assert.That(cylinder.CalculateArea(), Is.EqualTo(expected).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateVolume()
        {
            var cylinder = new Cylinder(3, 7);
            double expected = Math.PI * Math.Pow(3, 2) * 7;
            Assert.That(cylinder.CalculateVolume(), Is.EqualTo(expected).Within(0.001));
        }

        [Test]
        public void TestRectangleCalculateArea()
        {
            var rect = new Rectangle(4, 8);
            Assert.That(rect.CalculateArea(), Is.EqualTo(32));
        }

        [Test]
        public void TestRectangleCalculateVolume()
        {
            var rect = new Rectangle(4, 8);
            Assert.That(rect.CalculateVolume(), Is.EqualTo(0));
        }

        [Test]
        public void TestCubeCalculateArea()
        {
            var cube = new Cube(4);
            Assert.That(cube.CalculateArea(), Is.EqualTo(96));
        }

        [Test]
        public void TestCubeCalculateVolume()
        {
            var cube = new Cube(4);
            Assert.That(cube.CalculateVolume(), Is.EqualTo(64));
        }
    }
}