namespace FormsLegacy;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnEjercicio1_Click(object? sender, EventArgs e)
    {
        var frm = new frmEjercicio1();
        frm.Show();
    }

    private void btnEjercicio2_Click(object? sender, EventArgs e)
    {
        var frm = new frmEjercicio2();
        frm.Show();
    }
}
