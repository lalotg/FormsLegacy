namespace FormsLegacy;

public partial class frmEjercicio2 : Form
{
    public frmEjercicio2()
    {
        InitializeComponent();
    }
   

    private void frmEjercicio2_Load(object sender, System.EventArgs e)
    {
        datagridview1.DataSource = DB.ExecuteQuery("Select Id, Nombre From Materias");
        datagridview2.DataSource = DB.ExecuteQuery("Select Id,Nombre || ' ' || Apellido As Alumno From Alumnos");
    }
}
