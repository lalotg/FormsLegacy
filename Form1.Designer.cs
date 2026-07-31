namespace FormsLegacy;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Button btnEjercicio1;
    private System.Windows.Forms.Button btnEjercicio2;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(393, 183);
        Text = "Prueba Técnica";
        this.btnEjercicio1 = new System.Windows.Forms.Button();
        this.btnEjercicio1.Location = new System.Drawing.Point(158, 49);
        this.btnEjercicio1.Name = "btnEjercicio1";
        this.btnEjercicio1.Size = new System.Drawing.Size(75, 23);
        this.btnEjercicio1.TabIndex = 0;
        this.btnEjercicio1.Text = "Ejercicio 1";
        this.btnEjercicio1.Click += new System.EventHandler(this.btnEjercicio1_Click);
        this.Controls.Add(this.btnEjercicio1);
        this.btnEjercicio2 = new System.Windows.Forms.Button();
        this.btnEjercicio2.Location = new System.Drawing.Point(158, 87);
        this.btnEjercicio2.Name = "btnEjercicio2";
        this.btnEjercicio2.Size = new System.Drawing.Size(75, 23);
        this.btnEjercicio2.TabIndex = 1;
        this.btnEjercicio2.Text = "Ejercicio 2";
        this.btnEjercicio2.Click += new System.EventHandler(this.btnEjercicio2_Click);
        this.Controls.Add(this.btnEjercicio2);
    }

    #endregion
}
