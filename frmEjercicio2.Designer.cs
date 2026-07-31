namespace FormsLegacy;

partial class frmEjercicio2
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.DataGridView datagridview1;
    private System.Windows.Forms.DataGridView datagridview2;
    private System.Windows.Forms.DataGridView datagridview3;
    private System.Windows.Forms.Label label3;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(407, 468);
        Text = "Ejercicio 2";
        this.label1 = new System.Windows.Forms.Label();
        this.label1.Location = new System.Drawing.Point(8, 18);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(38, 15);
        this.label1.TabIndex = 0;
        this.label1.Text = "Materias";
        this.label1.AutoSize = true;
        this.Controls.Add(this.label1);
        this.label2 = new System.Windows.Forms.Label();
        this.label2.Location = new System.Drawing.Point(216, 18);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(40, 15);
        this.label2.TabIndex = 1;
        this.label2.Text = "Alumnos";
        this.label2.AutoSize = true;
        this.Controls.Add(this.label2);
        this.datagridview1 = new System.Windows.Forms.DataGridView();
        this.datagridview1.Location = new System.Drawing.Point(8, 33);
        this.datagridview1.Name = "datagridview1";
        this.datagridview1.TabIndex = 2;
        this.datagridview1.Size = new System.Drawing.Size(173, 150);
        this.Controls.Add(this.datagridview1);
        this.datagridview2 = new System.Windows.Forms.DataGridView();
        this.datagridview2.Location = new System.Drawing.Point(216, 33);
        this.datagridview2.Name = "datagridview2";
        this.datagridview2.TabIndex = 3;
        this.datagridview2.Size = new System.Drawing.Size(173, 150);
        this.Controls.Add(this.datagridview2);
        this.datagridview3 = new System.Windows.Forms.DataGridView();
        this.datagridview3.Location = new System.Drawing.Point(8, 212);
        this.datagridview3.Name = "datagridview3";
        this.datagridview3.TabIndex = 4;
        this.datagridview3.Size = new System.Drawing.Size(381, 240);
        this.Controls.Add(this.datagridview3);
        this.label3 = new System.Windows.Forms.Label();
        this.Load += new System.EventHandler(this.frmEjercicio2_Load);
        this.label3.Location = new System.Drawing.Point(8, 197);
        this.label3.Name = "label3";
        this.label3.Size = new System.Drawing.Size(38, 15);
        this.label3.TabIndex = 5;
        this.label3.Text = "Boleta de calificaciones";
        this.label3.AutoSize = true;
        this.Controls.Add(this.label3);
    }

    #endregion
}
