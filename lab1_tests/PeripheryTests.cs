using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Virtual;

namespace PeripheryTests
{
    [TestClass]
    public class PeripheryTests
    {
        [TestMethod]
        public void Periphery_Constructor_ValidManufacturer_SetsManufacturer()
        {
            var periphery = new Periphery("Logitech");
            Assert.AreEqual("Logitech", periphery.Manufacturer);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Periphery_Constructor_NullManufacturer_ThrowsException()
        {
            new Periphery(null);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Periphery_Constructor_EmptyManufacturer_ThrowsException()
        {
            new Periphery("");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Periphery_Constructor_ShortManufacturer_ThrowsException()
        {
            new Periphery("A");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Periphery_Constructor_ManufacturerWithOnlyWhitespace_ThrowsException()
        {
            new Periphery("   ");
        }

        [TestMethod]
        public void Periphery_Constructor_TrimsManufacturer()
        {
            var periphery = new Periphery("  Microsoft  ");
            Assert.AreEqual("Microsoft", periphery.Manufacturer);
        }

        [TestMethod]
        public void Periphery_Constructor_ManufacturerWithTwoCharacters_Valid()
        {
            var periphery = new Periphery("HP");
            Assert.AreEqual("HP", periphery.Manufacturer);
        }

        [TestMethod]
        public void Periphery_DefaultConstructor_UsesDefaultManufacturer()
        {
            var periphery = new Periphery();
            Assert.AreEqual("Undefined", periphery.Manufacturer);
        }
    }
}