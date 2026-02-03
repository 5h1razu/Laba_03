using Laba_03;
using System;
using System.Windows.Forms;

namespace NessusScannerClient
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}