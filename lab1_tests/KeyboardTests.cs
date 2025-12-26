using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Keyboards;
using Virtual;

namespace PeripheryTests
{
    [TestClass]
    public class KeyboardTests
    {
        [TestMethod]
        public void Keyboard_Constructor_ValidParameters_CreatesObject()
        {
            var keyboard = new Keyboard(
                "Black",
                Key.Mechanical,
                Connection.Wireless,
                true,
                "Corsair");

            Assert.AreEqual("Corsair", keyboard.Manufacturer);
            Assert.AreEqual("Black", keyboard.GetPrivateField<string>("Color"));
            Assert.AreEqual(Key.Mechanical, keyboard.GetPrivateField<Key>("KeysType"));
            Assert.AreEqual(Connection.Wireless, keyboard.GetPrivateField<Connection>("ConnectionType"));
            Assert.AreEqual(true, keyboard.GetPrivateField<bool>("HasBacklight"));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Keyboard_Constructor_InvalidColor_ThrowsException()
        {
            new Keyboard("Re");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Keyboard_Constructor_NullColor_ThrowsException()
        {
            new Keyboard(null);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Keyboard_Constructor_EmptyColor_ThrowsException()
        {
            new Keyboard("");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Keyboard_Constructor_ColorWithOnlyWhitespace_ThrowsException()
        {
            new Keyboard("   ");
        }

        [TestMethod]
        public void Keyboard_Constructor_DefaultParameters_UsesDefaults()
        {
            var keyboard = new Keyboard("Red");

            Assert.AreEqual("Red", keyboard.GetPrivateField<string>("Color"));
            Assert.AreEqual(Key.None, keyboard.GetPrivateField<Key>("KeysType"));
            Assert.AreEqual(Connection.None, keyboard.GetPrivateField<Connection>("ConnectionType"));
            Assert.AreEqual(false, keyboard.GetPrivateField<bool>("HasBacklight"));
            Assert.AreEqual("null", keyboard.Manufacturer);
        }

        [TestMethod]
        public void Keyboard_Constructor_TrimsColor()
        {
            var keyboard = new Keyboard("  Blue  ");
            Assert.AreEqual("Blue", keyboard.GetPrivateField<string>("Color"));
        }

        [TestMethod]
        public void Keyboard_Constructor_ColorWithThreeCharacters_Valid()
        {
            var keyboard = new Keyboard("Red");
            Assert.AreEqual("Red", keyboard.GetPrivateField<string>("Color"));
        }

        [TestMethod]
        public void Keyboard_InheritsFromPeriphery()
        {
            var keyboard = new Keyboard("Black");
            Assert.IsInstanceOfType(keyboard, typeof(Periphery));
        }

        [TestMethod]
        public void Keyboard_AllKeyTypes_CanBeSet()
        {
            var keyboard1 = new Keyboard("Black", Key.Membrane);
            Assert.AreEqual(Key.Membrane, keyboard1.GetPrivateField<Key>("KeysType"));

            var keyboard2 = new Keyboard("Black", Key.Mechanical);
            Assert.AreEqual(Key.Mechanical, keyboard2.GetPrivateField<Key>("KeysType"));

            var keyboard3 = new Keyboard("Black", Key.Optical);
            Assert.AreEqual(Key.Optical, keyboard3.GetPrivateField<Key>("KeysType"));

            var keyboard4 = new Keyboard("Black", Key.None);
            Assert.AreEqual(Key.None, keyboard4.GetPrivateField<Key>("KeysType"));
        }

        [TestMethod]
        public void Keyboard_AllConnectionTypes_CanBeSet()
        {
            var keyboard1 = new Keyboard("Black", connection_type: Connection.Wired);
            Assert.AreEqual(Connection.Wired, keyboard1.GetPrivateField<Connection>("ConnectionType"));

            var keyboard2 = new Keyboard("Black", connection_type: Connection.Wireless);
            Assert.AreEqual(Connection.Wireless, keyboard2.GetPrivateField<Connection>("ConnectionType"));

            var keyboard3 = new Keyboard("Black", connection_type: Connection.None);
            Assert.AreEqual(Connection.None, keyboard3.GetPrivateField<Connection>("ConnectionType"));
        }

        [TestMethod]
        public void Keyboard_Constructor_NullParameters_UsesDefaults()
        {
            var keyboard = new Keyboard("Black", null, null, null, "Manufacturer");

            Assert.AreEqual(Key.None, keyboard.GetPrivateField<Key>("KeysType"));
            Assert.AreEqual(Connection.None, keyboard.GetPrivateField<Connection>("ConnectionType"));
            Assert.AreEqual(false, keyboard.GetPrivateField<bool>("HasBacklight"));
        }
    }
}