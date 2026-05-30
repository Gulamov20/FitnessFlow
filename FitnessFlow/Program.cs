using FitnessFlow.Data;
using FitnessFlow.Forms;
using System;
using System.Windows.Forms;

namespace FitnessFlow
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DatabaseInitializer.Initialize();
            Application.Run(new LoginForm());
        }
    }
}