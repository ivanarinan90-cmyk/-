using System.Drawing;

using System.Windows.Forms;



namespace Бухгалтерия.Helpers

{

    public static class FormBackgroundHelper

    {

        public static Color FormColor => Color.FromArgb(245, 245, 245);



        public static void Apply(Form form)

        {

            form.BackgroundImage = null;

            form.BackColor = FormColor;

        }



        public static Color HeaderColor => Color.FromArgb(230, 230, 230);

    }

}


