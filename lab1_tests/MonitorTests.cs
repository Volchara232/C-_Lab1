using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Drawing;
using Monitor = Monitors.Monitor;
using Virtual;

namespace PeripheryTests
{
    [TestClass]
    public class MonitorTests
    {
        [TestMethod]
        public void Monitor_Constructor_ValidParameters_CreatesObject()
        {
            var monitor = new Monitor(
                new Size(2560, 1440),
                144,
                27.0,
                "Samsung");

            Assert.AreEqual("Samsung", monitor.Manufacturer);
            Assert.AreEqual(new Size(2560, 1440), monitor.GetPrivateField<Size>("Resolution"));
            Assert.AreEqual(144, monitor.GetPrivateField<int>("RefreshRate"));
            Assert.AreEqual(27.0, monitor.GetPrivateField<double>("ScreenSize"));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Monitor_Constructor_InvalidResolution_TooSmall_ThrowsException()
        {
            new Monitor(new Size(799, 600));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Monitor_Constructor_InvalidResolution_TooLarge_ThrowsException()
        {
            new Monitor(new Size(7681, 4320));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Monitor_Constructor_InvalidRefreshRate_TooLow_ThrowsException()
        {
            new Monitor(refreshRate: 54);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Monitor_Constructor_InvalidRefreshRate_TooHigh_ThrowsException()
        {
            new Monitor(refreshRate: 501);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Monitor_Constructor_InvalidScreenSize_TooSmall_ThrowsException()
        {
            new Monitor(screenSize: 9.9);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Monitor_Constructor_InvalidScreenSize_TooLarge_ThrowsException()
        {
            new Monitor(screenSize: 150.1);
        }

        [TestMethod]
        public void Monitor_Constructor_BoundaryValues_Valid()
        {
            var monitor1 = new Monitor(new Size(800, 600), 55, 10.0);
            Assert.AreEqual(new Size(800, 600), monitor1.GetPrivateField<Size>("Resolution"));
            Assert.AreEqual(55, monitor1.GetPrivateField<int>("RefreshRate"));
            Assert.AreEqual(10.0, monitor1.GetPrivateField<double>("ScreenSize"));

            var monitor2 = new Monitor(new Size(7680, 4320), 500, 150.0);
            Assert.AreEqual(new Size(7680, 4320), monitor2.GetPrivateField<Size>("Resolution"));
            Assert.AreEqual(500, monitor2.GetPrivateField<int>("RefreshRate"));
            Assert.AreEqual(150.0, monitor2.GetPrivateField<double>("ScreenSize"));
        }

        [TestMethod]
        public void Monitor_Constructor_DefaultParameters_UsesDefaults()
        {
            var monitor = new Monitor();

            Assert.AreEqual(new Size(1920, 1080), monitor.GetPrivateField<Size>("Resolution"));
            Assert.AreEqual(60, monitor.GetPrivateField<int>("RefreshRate"));
            Assert.AreEqual(23.8, monitor.GetPrivateField<double>("ScreenSize"));
            Assert.AreEqual("null", monitor.Manufacturer);
        }

        [TestMethod]
        public void Monitor_InheritsFromPeriphery()
        {
            var monitor = new Monitor();
            Assert.IsInstanceOfType(monitor, typeof(Periphery));
        }

        [TestMethod]
        public void Monitor_Constructor_NullParameters_UsesDefaults()
        {
            var monitor = new Monitor(null, null, null, "Dell");

            Assert.AreEqual(new Size(1920, 1080), monitor.GetPrivateField<Size>("Resolution"));
            Assert.AreEqual(60, monitor.GetPrivateField<int>("RefreshRate"));
            Assert.AreEqual(23.8, monitor.GetPrivateField<double>("ScreenSize"));
            Assert.AreEqual("Dell", monitor.Manufacturer);
        }

        [TestMethod]
        public void Monitor_Constructor_PartialParameters_UsesDefaultsForOthers()
        {
            var monitor = new Monitor(new Size(2560, 1440));
            Assert.AreEqual(new Size(2560, 1440), monitor.GetPrivateField<Size>("Resolution"));
            Assert.AreEqual(60, monitor.GetPrivateField<int>("RefreshRate"));
            Assert.AreEqual(23.8, monitor.GetPrivateField<double>("ScreenSize"));

            var monitor2 = new Monitor(refreshRate: 144);
            Assert.AreEqual(new Size(1920, 1080), monitor2.GetPrivateField<Size>("Resolution"));
            Assert.AreEqual(144, monitor2.GetPrivateField<int>("RefreshRate"));
            Assert.AreEqual(23.8, monitor2.GetPrivateField<double>("ScreenSize"));

            var monitor3 = new Monitor(screenSize: 27.0);
            Assert.AreEqual(new Size(1920, 1080), monitor3.GetPrivateField<Size>("Resolution"));
            Assert.AreEqual(60, monitor3.GetPrivateField<int>("RefreshRate"));
            Assert.AreEqual(27.0, monitor3.GetPrivateField<double>("ScreenSize"));
        }
    }
}