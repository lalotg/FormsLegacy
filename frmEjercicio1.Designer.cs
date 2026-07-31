namespace FormsLegacy;

partial class frmEjercicio1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.DataGridView datagridview1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox textbox1;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.TextBox textbox2;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.TextBox textbox3;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.TextBox textbox4;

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
        ClientSize = new System.Drawing.Size(389, 281);
        Text = "Ejercicio 1";
        this.label1 = new System.Windows.Forms.Label();
        this.label1.Location = new System.Drawing.Point(13, 13);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(38, 15);
        this.label1.TabIndex = 0;
        this.label1.Text = "Datos";
        this.Controls.Add(this.label1);
        this.datagridview1 = new System.Windows.Forms.DataGridView();
        this.datagridview1.Location = new System.Drawing.Point(13, 37);
        this.datagridview1.Name = "datagridview1";
        this.datagridview1.TabIndex = 1;
        this.datagridview1.Size = new System.Drawing.Size(171, 237);
        this.Controls.Add(this.datagridview1);
        this.label2 = new System.Windows.Forms.Label();
        this.label2.Location = new System.Drawing.Point(218, 30);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(50, 15);
        this.label2.TabIndex = 2;
        this.label2.Text = "Mayor:";
        this.label2.AutoSize = true;
        this.Controls.Add(this.label2);
        this.textbox1 = new System.Windows.Forms.TextBox();
        this.textbox1.Location = new System.Drawing.Point(218, 45);
        this.textbox1.Name = "textbox1";
        this.textbox1.Size = new System.Drawing.Size(100, 23);
        this.textbox1.TabIndex = 3;
        this.Controls.Add(this.textbox1);
        this.label3 = new System.Windows.Forms.Label();
        this.label3.Location = new System.Drawing.Point(218, 85);
        this.label3.Name = "label3";
        this.label3.Size = new System.Drawing.Size(38, 15);
        this.label3.TabIndex = 4;
        this.label3.Text = "Menor:";
        this.label3.AutoSize = true;
        this.Controls.Add(this.label3);
        this.textbox2 = new System.Windows.Forms.TextBox();
        this.textbox2.Location = new System.Drawing.Point(218, 100);
        this.textbox2.Name = "textbox2";
        this.textbox2.Size = new System.Drawing.Size(100, 23);
        this.textbox2.TabIndex = 5;
        this.Controls.Add(this.textbox2);
        this.label4 = new System.Windows.Forms.Label();
        this.label4.Location = new System.Drawing.Point(218, 135);
        this.label4.Name = "label4";
        this.label4.Size = new System.Drawing.Size(38, 15);
        this.label4.TabIndex = 6;
        this.label4.Text = "Suma:";
        this.label4.AutoSize = true;
        this.Controls.Add(this.label4);
        this.textbox3 = new System.Windows.Forms.TextBox();
        this.textbox3.Location = new System.Drawing.Point(218, 150);
        this.textbox3.Name = "textbox3";
        this.textbox3.Size = new System.Drawing.Size(100, 23);
        this.textbox3.TabIndex = 7;
        this.Controls.Add(this.textbox3);
        this.label5 = new System.Windows.Forms.Label();
        this.label5.Location = new System.Drawing.Point(218, 189);
        this.label5.Name = "label5";
        this.label5.Size = new System.Drawing.Size(38, 15);
        this.label5.TabIndex = 8;
        this.label5.Text = "Repetido:";
        this.label5.AutoSize = true;
        this.Controls.Add(this.label5);
        this.textbox4 = new System.Windows.Forms.TextBox();
        this.textbox4.Location = new System.Drawing.Point(218, 204);
        this.textbox4.Name = "textbox4";
        this.textbox4.Size = new System.Drawing.Size(100, 23);
        this.textbox4.TabIndex = 9;
        this.Controls.Add(this.textbox4);
    }

    #endregion
}
