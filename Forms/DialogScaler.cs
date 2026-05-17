using System.Drawing;
using System.Windows.Forms;

namespace ITAssetTicketingManager.Forms;

public static class DialogScaler
{
    public static void Scale(Form form, float factor)
    {
        // Override the factor to make it smaller as requested
        float actualFactor = 1.1f;

        form.SuspendLayout();

        // Scale the form dimensions and control bounds
        form.Scale(new SizeF(actualFactor, actualFactor));

        // Scale the fonts recursively
        ScaleFonts(form, actualFactor);

        form.ResumeLayout(true);
    }

    private static void ScaleFonts(Control ctrl, float factor)
    {
        ctrl.Font = new Font(ctrl.Font.FontFamily, ctrl.Font.Size * factor, ctrl.Font.Style);
        foreach (Control child in ctrl.Controls)
        {
            ScaleFonts(child, factor);
        }
    }
}
