using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace television
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Ativa estilos visuais para a aplicação
            Application.EnableVisualStyles();
            // Configura a renderização de texto
            Application.SetCompatibleTextRenderingDefault(false);
            // Executa o formulário principal
            Application.Run(new Television());
        }
    }
}
