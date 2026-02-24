using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lvl2_Task5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnCreate;
        private Button btnShift;
        private Button btnReset;
        private Button btnCustomArray;
        private ListBox listBoxOriginal;
        private ListBox listBoxResult;
        private Label lblStatus;
        private Label lblResult;
        private Label label1;
        private Label label2;
        private Label label3;

        private Panel panelCustomInput;
        private TextBox txtCustom1;
        private TextBox txtCustom2;
        private TextBox txtCustom3;
        private TextBox txtCustom4;
        private TextBox txtCustom5;
        private Button btnSubmitCustom;
        private Button btnCancelCustom;
        private Label label4;
        private Label label5;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnCreate = new Button();
            this.btnShift = new Button();
            this.btnReset = new Button();
            this.btnCustomArray = new Button();
            this.listBoxOriginal = new ListBox();
            this.listBoxResult = new ListBox();
            this.lblStatus = new Label();
            this.lblResult = new Label();
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();

            this.panelCustomInput = new Panel();
            this.txtCustom1 = new TextBox();
            this.txtCustom2 = new TextBox();
            this.txtCustom3 = new TextBox();
            this.txtCustom4 = new TextBox();
            this.txtCustom5 = new TextBox();
            this.btnSubmitCustom = new Button();
            this.btnCancelCustom = new Button();
            this.label4 = new Label();
            this.label5 = new Label();
            this.panelCustomInput.SuspendLayout();
            this.SuspendLayout();

            this.label1.AutoSize = true;
            this.label1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.label1.Location = new Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new Size(249, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Сдвиг элементов";

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(12, 40);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(182, 13);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Нажмите 'Создать массив' для начала";

            this.btnCreate.Location = new Point(15, 60);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new Size(120, 30);
            this.btnCreate.TabIndex = 2;
            this.btnCreate.Text = "Создать [1,2,3,4,5]";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new EventHandler(this.btnCreate_Click);

            this.btnCustomArray.Location = new Point(150, 60);
            this.btnCustomArray.Name = "btnCustomArray";
            this.btnCustomArray.Size = new Size(120, 30);
            this.btnCustomArray.TabIndex = 3;
            this.btnCustomArray.Text = "Свой массив";
            this.btnCustomArray.UseVisualStyleBackColor = true;
            this.btnCustomArray.Click += new EventHandler(this.btnCustomArray_Click);

            this.panelCustomInput.BorderStyle = BorderStyle.FixedSingle;
            this.panelCustomInput.Controls.Add(this.label5);
            this.panelCustomInput.Controls.Add(this.label4);
            this.panelCustomInput.Controls.Add(this.txtCustom5);
            this.panelCustomInput.Controls.Add(this.txtCustom4);
            this.panelCustomInput.Controls.Add(this.txtCustom3);
            this.panelCustomInput.Controls.Add(this.txtCustom2);
            this.panelCustomInput.Controls.Add(this.txtCustom1);
            this.panelCustomInput.Controls.Add(this.btnCancelCustom);
            this.panelCustomInput.Controls.Add(this.btnSubmitCustom);
            this.panelCustomInput.Location = new Point(290, 60);
            this.panelCustomInput.Name = "panelCustomInput";
            this.panelCustomInput.Size = new Size(300, 150);
            this.panelCustomInput.TabIndex = 11;
            this.panelCustomInput.Visible = false;

            this.label4.AutoSize = true;
            this.label4.Location = new Point(10, 10);
            this.label4.Name = "label4";
            this.label4.Size = new Size(92, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Введите 5 чисел:";

            this.txtCustom1.Location = new Point(13, 30);
            this.txtCustom1.Name = "txtCustom1";
            this.txtCustom1.Size = new Size(50, 20);
            this.txtCustom1.TabIndex = 1;

            this.txtCustom2.Location = new Point(69, 30);
            this.txtCustom2.Name = "txtCustom2";
            this.txtCustom2.Size = new Size(50, 20);
            this.txtCustom2.TabIndex = 2;

            this.txtCustom3.Location = new Point(125, 30);
            this.txtCustom3.Name = "txtCustom3";
            this.txtCustom3.Size = new Size(50, 20);
            this.txtCustom3.TabIndex = 3;

            this.txtCustom4.Location = new Point(181, 30);
            this.txtCustom4.Name = "txtCustom4";
            this.txtCustom4.Size = new Size(50, 20);
            this.txtCustom4.TabIndex = 4;

            this.txtCustom5.Location = new Point(237, 30);
            this.txtCustom5.Name = "txtCustom5";
            this.txtCustom5.Size = new Size(50, 20);
            this.txtCustom5.TabIndex = 5;

            this.label5.AutoSize = true;
            this.label5.Location = new Point(10, 60);
            this.label5.Name = "label5";
            this.label5.Size = new Size(170, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "Пример: 10 20 30 40 50";

            this.btnSubmitCustom.Location = new Point(13, 90);
            this.btnSubmitCustom.Name = "btnSubmitCustom";
            this.btnSubmitCustom.Size = new Size(120, 30);
            this.btnSubmitCustom.TabIndex = 7;
            this.btnSubmitCustom.Text = "Применить";
            this.btnSubmitCustom.UseVisualStyleBackColor = true;
            this.btnSubmitCustom.Click += new EventHandler(this.btnSubmitCustom_Click);

            this.btnCancelCustom.Location = new Point(150, 90);
            this.btnCancelCustom.Name = "btnCancelCustom";
            this.btnCancelCustom.Size = new Size(120, 30);
            this.btnCancelCustom.TabIndex = 8;
            this.btnCancelCustom.Text = "Отмена";
            this.btnCancelCustom.UseVisualStyleBackColor = true;
            this.btnCancelCustom.Click += new EventHandler(this.btnCancelCustom_Click);

            this.label2.AutoSize = true;
            this.label2.Location = new Point(15, 220);
            this.label2.Name = "label2";
            this.label2.Size = new Size(94, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Исходный массив:";

            this.listBoxOriginal.FormattingEnabled = true;
            this.listBoxOriginal.Location = new Point(15, 240);
            this.listBoxOriginal.Name = "listBoxOriginal";
            this.listBoxOriginal.Size = new Size(200, 95);
            this.listBoxOriginal.TabIndex = 5;

            this.lblResult.AutoSize = true;
            this.lblResult.Location = new Point(230, 220);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new Size(62, 13);
            this.lblResult.TabIndex = 6;
            this.lblResult.Text = "Результат:";

            this.listBoxResult.FormattingEnabled = true;
            this.listBoxResult.Location = new Point(230, 240);
            this.listBoxResult.Name = "listBoxResult";
            this.listBoxResult.Size = new Size(200, 95);
            this.listBoxResult.TabIndex = 7;

            this.btnShift.Enabled = false;
            this.btnShift.Location = new Point(15, 350);
            this.btnShift.Name = "btnShift";
            this.btnShift.Size = new Size(150, 40);
            this.btnShift.TabIndex = 8;
            this.btnShift.Text = "Сдвинуть вправо";
            this.btnShift.UseVisualStyleBackColor = true;
            this.btnShift.Click += new EventHandler(this.btnShift_Click);

            this.btnReset.Enabled = false;
            this.btnReset.Location = new Point(180, 350);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new Size(100, 40);
            this.btnReset.TabIndex = 9;
            this.btnReset.Text = "Сброс";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new EventHandler(this.btnReset_Click);

            this.label3.AutoSize = true;
            this.label3.ForeColor = Color.Gray;
            this.label3.Location = new Point(15, 400);
            this.label3.Name = "label3";
            this.label3.Size = new Size(240, 13);
            this.label3.TabIndex = 10;

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(614, 441);
            this.Controls.Add(this.panelCustomInput);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnShift);
            this.Controls.Add(this.listBoxResult);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.listBoxOriginal);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnCustomArray);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Сдвиг элементов";
            this.panelCustomInput.ResumeLayout(false);
            this.panelCustomInput.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}