namespace PaymentTerminal.Helpers;

public static class Ui
{
    public static void FitToWorkingArea(Form form)
    {
        Rectangle area = Screen.FromControl(form).WorkingArea;
        int width = Math.Min(form.Width, area.Width);
        int height = Math.Min(form.Height, area.Height);
        if (width == form.Width && height == form.Height) return;
        form.Size = new Size(width, height);
        form.Location = new Point(area.Left + (area.Width - width) / 2,
            area.Top + (area.Height - height) / 2);
    }

    public static void Safe(Action action)
    {
        try { action(); }
        catch (InvalidOperationException ex) { MessageBox.Show(ex.Message, "PayPoint", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.WriteLine(ex);
            MessageBox.Show("Əməliyyat alınmadı. Məlumatları və database bağlantısını yoxlayın.",
                "PayPoint", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
