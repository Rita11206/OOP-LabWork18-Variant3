namespace Lab18_Variant3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblArrayInput = new System.Windows.Forms.Label();
            this.txtArrayInput = new System.Windows.Forms.TextBox();
            this.btnSolveArray = new System.Windows.Forms.Button();
            this.txtArrayResult = new System.Windows.Forms.TextBox();
            this.lblRows = new System.Windows.Forms.Label();
            this.lblCols = new System.Windows.Forms.Label();
            this.txtRows = new System.Windows.Forms.TextBox();
            this.txtCols = new System.Windows.Forms.TextBox();
            this.lblMatrixInput = new System.Windows.Forms.Label();
            this.txtMatrixInput = new System.Windows.Forms.TextBox();
            this.btnCreateMatrix = new System.Windows.Forms.Button();
            this.txtMatrixResult = new System.Windows.Forms.TextBox();
            this.lblSecondRowCol = new System.Windows.Forms.Label();
            this.txtSecondRowCol = new System.Windows.Forms.TextBox();
            this.btnShowSecondRowElement = new System.Windows.Forms.Button();
            this.lblAnyRow = new System.Windows.Forms.Label();
            this.lblAnyCol = new System.Windows.Forms.Label();
            this.txtAnyRow = new System.Windows.Forms.TextBox();
            this.txtAnyCol = new System.Windows.Forms.TextBox();
            this.btnShowAnyElement = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblArrayInput
            // 
            this.lblArrayInput.AutoSize = true;
            this.lblArrayInput.Location = new System.Drawing.Point(12, 9);
            this.lblArrayInput.Name = "lblArrayInput";
            this.lblArrayInput.Size = new System.Drawing.Size(246, 16);
            this.lblArrayInput.TabIndex = 0;
            this.lblArrayInput.Text = "1) Одновимірний масив (через пробіл):";
            // 
            // txtArrayInput
            // 
            this.txtArrayInput.Location = new System.Drawing.Point(15, 28);
            this.txtArrayInput.Multiline = true;
            this.txtArrayInput.Name = "txtArrayInput";
            this.txtArrayInput.Size = new System.Drawing.Size(500, 50);
            this.txtArrayInput.TabIndex = 1;
            // 
            // btnSolveArray
            // 
            this.btnSolveArray.Location = new System.Drawing.Point(15, 84);
            this.btnSolveArray.Name = "btnSolveArray";
            this.btnSolveArray.Size = new System.Drawing.Size(160, 30);
            this.btnSolveArray.TabIndex = 2;
            this.btnSolveArray.Text = "Обчислити";
            this.btnSolveArray.UseVisualStyleBackColor = true;
            this.btnSolveArray.Click += new System.EventHandler(this.btnSolveArray_Click);
            // 
            // txtArrayResult
            // 
            this.txtArrayResult.Location = new System.Drawing.Point(15, 120);
            this.txtArrayResult.Multiline = true;
            this.txtArrayResult.Name = "txtArrayResult";
            this.txtArrayResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtArrayResult.Size = new System.Drawing.Size(500, 180);
            this.txtArrayResult.TabIndex = 3;
            // 
            // lblRows
            // 
            this.lblRows.AutoSize = true;
            this.lblRows.Location = new System.Drawing.Point(12, 320);
            this.lblRows.Name = "lblRows";
            this.lblRows.Size = new System.Drawing.Size(53, 16);
            this.lblRows.TabIndex = 4;
            this.lblRows.Text = "Рядки:";
            // 
            // lblCols
            // 
            this.lblCols.AutoSize = true;
            this.lblCols.Location = new System.Drawing.Point(140, 320);
            this.lblCols.Name = "lblCols";
            this.lblCols.Size = new System.Drawing.Size(71, 16);
            this.lblCols.TabIndex = 5;
            this.lblCols.Text = "Стовпці:";
            // 
            // txtRows
            // 
            this.txtRows.Location = new System.Drawing.Point(71, 317);
            this.txtRows.Name = "txtRows";
            this.txtRows.Size = new System.Drawing.Size(50, 22);
            this.txtRows.TabIndex = 6;
            // 
            // txtCols
            // 
            this.txtCols.Location = new System.Drawing.Point(217, 317);
            this.txtCols.Name = "txtCols";
            this.txtCols.Size = new System.Drawing.Size(50, 22);
            this.txtCols.TabIndex = 7;
            // 
            // lblMatrixInput
            // 
            this.lblMatrixInput.AutoSize = true;
            this.lblMatrixInput.Location = new System.Drawing.Point(12, 351);
            this.lblMatrixInput.Name = "lblMatrixInput";
            this.lblMatrixInput.Size = new System.Drawing.Size(244, 16);
            this.lblMatrixInput.TabIndex = 8;
            this.lblMatrixInput.Text = "2) Двовимірний масив (через пробіл):";
            // 
            // txtMatrixInput
            // 
            this.txtMatrixInput.Location = new System.Drawing.Point(15, 370);
            this.txtMatrixInput.Multiline = true;
            this.txtMatrixInput.Name = "txtMatrixInput";
            this.txtMatrixInput.Size = new System.Drawing.Size(500, 60);
            this.txtMatrixInput.TabIndex = 9;
            // 
            // btnCreateMatrix
            // 
            this.btnCreateMatrix.Location = new System.Drawing.Point(15, 436);
            this.btnCreateMatrix.Name = "btnCreateMatrix";
            this.btnCreateMatrix.Size = new System.Drawing.Size(160, 30);
            this.btnCreateMatrix.TabIndex = 10;
            this.btnCreateMatrix.Text = "Створити масив";
            this.btnCreateMatrix.UseVisualStyleBackColor = true;
            this.btnCreateMatrix.Click += new System.EventHandler(this.btnCreateMatrix_Click);
            // 
            // txtMatrixResult
            // 
            this.txtMatrixResult.Location = new System.Drawing.Point(15, 472);
            this.txtMatrixResult.Multiline = true;
            this.txtMatrixResult.Name = "txtMatrixResult";
            this.txtMatrixResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMatrixResult.Size = new System.Drawing.Size(500, 130);
            this.txtMatrixResult.TabIndex = 11;
            // 
            // lblSecondRowCol
            // 
            this.lblSecondRowCol.AutoSize = true;
            this.lblSecondRowCol.Location = new System.Drawing.Point(540, 370);
            this.lblSecondRowCol.Name = "lblSecondRowCol";
            this.lblSecondRowCol.Size = new System.Drawing.Size(171, 16);
            this.lblSecondRowCol.TabIndex = 12;
            this.lblSecondRowCol.Text = "Стовпець 2-го рядка (0..):";
            // 
            // txtSecondRowCol
            // 
            this.txtSecondRowCol.Location = new System.Drawing.Point(543, 389);
            this.txtSecondRowCol.Name = "txtSecondRowCol";
            this.txtSecondRowCol.Size = new System.Drawing.Size(100, 22);
            this.txtSecondRowCol.TabIndex = 13;
            // 
            // btnShowSecondRowElement
            // 
            this.btnShowSecondRowElement.Location = new System.Drawing.Point(543, 417);
            this.btnShowSecondRowElement.Name = "btnShowSecondRowElement";
            this.btnShowSecondRowElement.Size = new System.Drawing.Size(190, 30);
            this.btnShowSecondRowElement.TabIndex = 14;
            this.btnShowSecondRowElement.Text = "Показати елемент 2-го рядка";
            this.btnShowSecondRowElement.UseVisualStyleBackColor = true;
            this.btnShowSecondRowElement.Click += new System.EventHandler(this.btnShowSecondRowElement_Click);
            // 
            // lblAnyRow
            // 
            this.lblAnyRow.AutoSize = true;
            this.lblAnyRow.Location = new System.Drawing.Point(543, 472);
            this.lblAnyRow.Name = "lblAnyRow";
            this.lblAnyRow.Size = new System.Drawing.Size(51, 16);
            this.lblAnyRow.TabIndex = 15;
            this.lblAnyRow.Text = "Рядок:";
            // 
            // lblAnyCol
            // 
            this.lblAnyCol.AutoSize = true;
            this.lblAnyCol.Location = new System.Drawing.Point(543, 524);
            this.lblAnyCol.Name = "lblAnyCol";
            this.lblAnyCol.Size = new System.Drawing.Size(69, 16);
            this.lblAnyCol.TabIndex = 16;
            this.lblAnyCol.Text = "Стовпець:";
            // 
            // txtAnyRow
            // 
            this.txtAnyRow.Location = new System.Drawing.Point(543, 491);
            this.txtAnyRow.Name = "txtAnyRow";
            this.txtAnyRow.Size = new System.Drawing.Size(100, 22);
            this.txtAnyRow.TabIndex = 17;
            // 
            // txtAnyCol
            // 
            this.txtAnyCol.Location = new System.Drawing.Point(543, 543);
            this.txtAnyCol.Name = "txtAnyCol";
            this.txtAnyCol.Size = new System.Drawing.Size(100, 22);
            this.txtAnyCol.TabIndex = 18;
            // 
            // btnShowAnyElement
            // 
            this.btnShowAnyElement.Location = new System.Drawing.Point(543, 571);
            this.btnShowAnyElement.Name = "btnShowAnyElement";
            this.btnShowAnyElement.Size = new System.Drawing.Size(190, 30);
            this.btnShowAnyElement.TabIndex = 19;
            this.btnShowAnyElement.Text = "Показати будь-який елемент";
            this.btnShowAnyElement.UseVisualStyleBackColor = true;
            this.btnShowAnyElement.Click += new System.EventHandler(this.btnShowAnyElement_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 620);
            this.Controls.Add(this.btnShowAnyElement);
            this.Controls.Add(this.txtAnyCol);
            this.Controls.Add(this.txtAnyRow);
            this.Controls.Add(this.lblAnyCol);
            this.Controls.Add(this.lblAnyRow);
            this.Controls.Add(this.btnShowSecondRowElement);
            this.Controls.Add(this.txtSecondRowCol);
            this.Controls.Add(this.lblSecondRowCol);
            this.Controls.Add(this.txtMatrixResult);
            this.Controls.Add(this.btnCreateMatrix);
            this.Controls.Add(this.txtMatrixInput);
            this.Controls.Add(this.lblMatrixInput);
            this.Controls.Add(this.txtCols);
            this.Controls.Add(this.txtRows);
            this.Controls.Add(this.lblCols);
            this.Controls.Add(this.lblRows);
            this.Controls.Add(this.txtArrayResult);
            this.Controls.Add(this.btnSolveArray);
            this.Controls.Add(this.txtArrayInput);
            this.Controls.Add(this.lblArrayInput);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторна робота 18 - Варіант 3";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblArrayInput;
        private System.Windows.Forms.TextBox txtArrayInput;
        private System.Windows.Forms.Button btnSolveArray;
        private System.Windows.Forms.TextBox txtArrayResult;
        private System.Windows.Forms.Label lblRows;
        private System.Windows.Forms.Label lblCols;
        private System.Windows.Forms.TextBox txtRows;
        private System.Windows.Forms.TextBox txtCols;
        private System.Windows.Forms.Label lblMatrixInput;
        private System.Windows.Forms.TextBox txtMatrixInput;
        private System.Windows.Forms.Button btnCreateMatrix;
        private System.Windows.Forms.TextBox txtMatrixResult;
        private System.Windows.Forms.Label lblSecondRowCol;
        private System.Windows.Forms.TextBox txtSecondRowCol;
        private System.Windows.Forms.Button btnShowSecondRowElement;
        private System.Windows.Forms.Label lblAnyRow;
        private System.Windows.Forms.Label lblAnyCol;
        private System.Windows.Forms.TextBox txtAnyRow;
        private System.Windows.Forms.TextBox txtAnyCol;
        private System.Windows.Forms.Button btnShowAnyElement;
    }
}