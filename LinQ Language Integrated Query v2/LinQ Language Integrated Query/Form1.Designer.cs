namespace LinQ_Language_Integrated_Query
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lbx = new System.Windows.Forms.ListBox();
            this.btnLastOrDefault = new System.Windows.Forms.Button();
            this.btnElementAt = new System.Windows.Forms.Button();
            this.btnSelectMany = new System.Windows.Forms.Button();
            this.btnSingle = new System.Windows.Forms.Button();
            this.btnZip = new System.Windows.Forms.Button();
            this.btnLast = new System.Windows.Forms.Button();
            this.btnFirst = new System.Windows.Forms.Button();
            this.btnThenBy = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.btnUnionQueryMeth = new System.Windows.Forms.Button();
            this.btnFirstOrDefault = new System.Windows.Forms.Button();
            this.btnSingleOrDefault = new System.Windows.Forms.Button();
            this.btnArrayUnion = new System.Windows.Forms.Button();
            this.btnElementAtOrDefault = new System.Windows.Forms.Button();
            this.btnQueryDTintoDT = new System.Windows.Forms.Button();
            this.btnReverse = new System.Windows.Forms.Button();
            this.btnRepeat = new System.Windows.Forms.Button();
            this.btnToLookup = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbx
            // 
            this.lbx.Font = new System.Drawing.Font("Droid Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbx.FormattingEnabled = true;
            this.lbx.ItemHeight = 19;
            this.lbx.Location = new System.Drawing.Point(10, 10);
            this.lbx.Name = "lbx";
            this.lbx.Size = new System.Drawing.Size(402, 346);
            this.lbx.TabIndex = 10;
            // 
            // btnLastOrDefault
            // 
            this.btnLastOrDefault.BackColor = System.Drawing.Color.DarkRed;
            this.btnLastOrDefault.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnLastOrDefault.ForeColor = System.Drawing.Color.Pink;
            this.btnLastOrDefault.Location = new System.Drawing.Point(418, 49);
            this.btnLastOrDefault.Name = "btnLastOrDefault";
            this.btnLastOrDefault.Size = new System.Drawing.Size(221, 33);
            this.btnLastOrDefault.TabIndex = 12;
            this.btnLastOrDefault.Text = "LastOrDefault";
            this.btnLastOrDefault.UseVisualStyleBackColor = false;
            this.btnLastOrDefault.Click += new System.EventHandler(this.btnLastOrDefault_Click);
            // 
            // btnElementAt
            // 
            this.btnElementAt.BackColor = System.Drawing.Color.Navy;
            this.btnElementAt.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnElementAt.ForeColor = System.Drawing.Color.Yellow;
            this.btnElementAt.Location = new System.Drawing.Point(645, 10);
            this.btnElementAt.Name = "btnElementAt";
            this.btnElementAt.Size = new System.Drawing.Size(221, 33);
            this.btnElementAt.TabIndex = 16;
            this.btnElementAt.Text = "ElementAt";
            this.btnElementAt.UseVisualStyleBackColor = false;
            this.btnElementAt.Click += new System.EventHandler(this.btnElementAt_Click);
            // 
            // btnSelectMany
            // 
            this.btnSelectMany.BackColor = System.Drawing.Color.DarkRed;
            this.btnSelectMany.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnSelectMany.ForeColor = System.Drawing.Color.Pink;
            this.btnSelectMany.Location = new System.Drawing.Point(418, 244);
            this.btnSelectMany.Name = "btnSelectMany";
            this.btnSelectMany.Size = new System.Drawing.Size(221, 33);
            this.btnSelectMany.TabIndex = 17;
            this.btnSelectMany.Text = "Select Many";
            this.btnSelectMany.UseVisualStyleBackColor = false;
            this.btnSelectMany.Click += new System.EventHandler(this.btnSelectMany_Click);
            // 
            // btnSingle
            // 
            this.btnSingle.BackColor = System.Drawing.Color.Navy;
            this.btnSingle.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnSingle.ForeColor = System.Drawing.Color.Yellow;
            this.btnSingle.Location = new System.Drawing.Point(646, 49);
            this.btnSingle.Name = "btnSingle";
            this.btnSingle.Size = new System.Drawing.Size(221, 33);
            this.btnSingle.TabIndex = 19;
            this.btnSingle.Text = "Single";
            this.btnSingle.UseVisualStyleBackColor = false;
            this.btnSingle.Click += new System.EventHandler(this.btnSingle_Click);
            // 
            // btnZip
            // 
            this.btnZip.BackColor = System.Drawing.Color.DarkRed;
            this.btnZip.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnZip.ForeColor = System.Drawing.Color.Pink;
            this.btnZip.Location = new System.Drawing.Point(418, 323);
            this.btnZip.Name = "btnZip";
            this.btnZip.Size = new System.Drawing.Size(221, 33);
            this.btnZip.TabIndex = 20;
            this.btnZip.Text = "Zip";
            this.btnZip.UseVisualStyleBackColor = false;
            this.btnZip.Click += new System.EventHandler(this.btnZip_Click);
            // 
            // btnLast
            // 
            this.btnLast.BackColor = System.Drawing.Color.DarkRed;
            this.btnLast.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnLast.ForeColor = System.Drawing.Color.Pink;
            this.btnLast.Location = new System.Drawing.Point(418, 127);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(221, 33);
            this.btnLast.TabIndex = 26;
            this.btnLast.Text = "Last";
            this.btnLast.UseVisualStyleBackColor = false;
            this.btnLast.Click += new System.EventHandler(this.btnLast_Click);
            // 
            // btnFirst
            // 
            this.btnFirst.BackColor = System.Drawing.Color.DarkRed;
            this.btnFirst.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnFirst.ForeColor = System.Drawing.Color.Pink;
            this.btnFirst.Location = new System.Drawing.Point(418, 88);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(221, 33);
            this.btnFirst.TabIndex = 27;
            this.btnFirst.Text = "First";
            this.btnFirst.UseVisualStyleBackColor = false;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            // 
            // btnThenBy
            // 
            this.btnThenBy.BackColor = System.Drawing.Color.DarkRed;
            this.btnThenBy.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnThenBy.ForeColor = System.Drawing.Color.Pink;
            this.btnThenBy.Location = new System.Drawing.Point(418, 283);
            this.btnThenBy.Name = "btnThenBy";
            this.btnThenBy.Size = new System.Drawing.Size(221, 33);
            this.btnThenBy.TabIndex = 29;
            this.btnThenBy.Text = "ThenBy";
            this.btnThenBy.UseVisualStyleBackColor = false;
            this.btnThenBy.Click += new System.EventHandler(this.btnThenBy_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.BackColor = System.Drawing.Color.DarkRed;
            this.btnSelect.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnSelect.ForeColor = System.Drawing.Color.Pink;
            this.btnSelect.Location = new System.Drawing.Point(418, 205);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(221, 33);
            this.btnSelect.TabIndex = 31;
            this.btnSelect.Text = "Select";
            this.btnSelect.UseVisualStyleBackColor = false;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // btnUnionQueryMeth
            // 
            this.btnUnionQueryMeth.BackColor = System.Drawing.Color.DarkRed;
            this.btnUnionQueryMeth.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnUnionQueryMeth.ForeColor = System.Drawing.Color.Pink;
            this.btnUnionQueryMeth.Location = new System.Drawing.Point(418, 166);
            this.btnUnionQueryMeth.Name = "btnUnionQueryMeth";
            this.btnUnionQueryMeth.Size = new System.Drawing.Size(221, 33);
            this.btnUnionQueryMeth.TabIndex = 32;
            this.btnUnionQueryMeth.Text = "Union Query";
            this.btnUnionQueryMeth.UseVisualStyleBackColor = false;
            this.btnUnionQueryMeth.Click += new System.EventHandler(this.btnUnionQueryMeth_Click);
            // 
            // btnFirstOrDefault
            // 
            this.btnFirstOrDefault.BackColor = System.Drawing.Color.DarkRed;
            this.btnFirstOrDefault.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnFirstOrDefault.ForeColor = System.Drawing.Color.Pink;
            this.btnFirstOrDefault.Location = new System.Drawing.Point(418, 10);
            this.btnFirstOrDefault.Name = "btnFirstOrDefault";
            this.btnFirstOrDefault.Size = new System.Drawing.Size(221, 33);
            this.btnFirstOrDefault.TabIndex = 33;
            this.btnFirstOrDefault.Text = "FirstOrDefault";
            this.btnFirstOrDefault.UseVisualStyleBackColor = false;
            this.btnFirstOrDefault.Click += new System.EventHandler(this.btnFirstOrDefault_Click);
            // 
            // btnSingleOrDefault
            // 
            this.btnSingleOrDefault.BackColor = System.Drawing.Color.Navy;
            this.btnSingleOrDefault.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnSingleOrDefault.ForeColor = System.Drawing.Color.Yellow;
            this.btnSingleOrDefault.Location = new System.Drawing.Point(645, 88);
            this.btnSingleOrDefault.Name = "btnSingleOrDefault";
            this.btnSingleOrDefault.Size = new System.Drawing.Size(221, 33);
            this.btnSingleOrDefault.TabIndex = 34;
            this.btnSingleOrDefault.Text = "SingleOrDefault";
            this.btnSingleOrDefault.UseVisualStyleBackColor = false;
            this.btnSingleOrDefault.Click += new System.EventHandler(this.btnSingleOrDefault_Click);
            // 
            // btnArrayUnion
            // 
            this.btnArrayUnion.BackColor = System.Drawing.Color.Navy;
            this.btnArrayUnion.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnArrayUnion.ForeColor = System.Drawing.Color.Yellow;
            this.btnArrayUnion.Location = new System.Drawing.Point(645, 127);
            this.btnArrayUnion.Name = "btnArrayUnion";
            this.btnArrayUnion.Size = new System.Drawing.Size(221, 33);
            this.btnArrayUnion.TabIndex = 36;
            this.btnArrayUnion.Text = "Array Union";
            this.btnArrayUnion.UseVisualStyleBackColor = false;
            this.btnArrayUnion.Click += new System.EventHandler(this.btnArrayUnion_Click);
            // 
            // btnElementAtOrDefault
            // 
            this.btnElementAtOrDefault.BackColor = System.Drawing.Color.Navy;
            this.btnElementAtOrDefault.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnElementAtOrDefault.ForeColor = System.Drawing.Color.Yellow;
            this.btnElementAtOrDefault.Location = new System.Drawing.Point(646, 166);
            this.btnElementAtOrDefault.Name = "btnElementAtOrDefault";
            this.btnElementAtOrDefault.Size = new System.Drawing.Size(221, 33);
            this.btnElementAtOrDefault.TabIndex = 37;
            this.btnElementAtOrDefault.Text = "ElementAtOrDefault";
            this.btnElementAtOrDefault.UseVisualStyleBackColor = false;
            this.btnElementAtOrDefault.Click += new System.EventHandler(this.btnElementAtOrDefault_Click);
            // 
            // btnQueryDTintoDT
            // 
            this.btnQueryDTintoDT.BackColor = System.Drawing.Color.Navy;
            this.btnQueryDTintoDT.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnQueryDTintoDT.ForeColor = System.Drawing.Color.Yellow;
            this.btnQueryDTintoDT.Location = new System.Drawing.Point(645, 323);
            this.btnQueryDTintoDT.Name = "btnQueryDTintoDT";
            this.btnQueryDTintoDT.Size = new System.Drawing.Size(221, 33);
            this.btnQueryDTintoDT.TabIndex = 39;
            this.btnQueryDTintoDT.Text = "Query DT into DT";
            this.btnQueryDTintoDT.UseVisualStyleBackColor = false;
            this.btnQueryDTintoDT.Click += new System.EventHandler(this.btnQueryDTintoDT_Click);
            // 
            // btnReverse
            // 
            this.btnReverse.BackColor = System.Drawing.Color.Navy;
            this.btnReverse.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnReverse.ForeColor = System.Drawing.Color.Yellow;
            this.btnReverse.Location = new System.Drawing.Point(646, 206);
            this.btnReverse.Name = "btnReverse";
            this.btnReverse.Size = new System.Drawing.Size(220, 31);
            this.btnReverse.TabIndex = 40;
            this.btnReverse.Text = "Reverse";
            this.btnReverse.UseVisualStyleBackColor = false;
            this.btnReverse.Click += new System.EventHandler(this.btnReverse_Click);
            // 
            // btnRepeat
            // 
            this.btnRepeat.BackColor = System.Drawing.Color.Navy;
            this.btnRepeat.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnRepeat.ForeColor = System.Drawing.Color.Yellow;
            this.btnRepeat.Location = new System.Drawing.Point(646, 244);
            this.btnRepeat.Name = "btnRepeat";
            this.btnRepeat.Size = new System.Drawing.Size(220, 31);
            this.btnRepeat.TabIndex = 41;
            this.btnRepeat.Text = "Repeat";
            this.btnRepeat.UseVisualStyleBackColor = false;
            this.btnRepeat.Click += new System.EventHandler(this.btnRepeat_Click);
            // 
            // btnToLookup
            // 
            this.btnToLookup.BackColor = System.Drawing.Color.Navy;
            this.btnToLookup.Font = new System.Drawing.Font("Droid Serif", 12.25F, System.Drawing.FontStyle.Bold);
            this.btnToLookup.ForeColor = System.Drawing.Color.Yellow;
            this.btnToLookup.Location = new System.Drawing.Point(645, 283);
            this.btnToLookup.Name = "btnToLookup";
            this.btnToLookup.Size = new System.Drawing.Size(221, 33);
            this.btnToLookup.TabIndex = 42;
            this.btnToLookup.Text = "ToLookup";
            this.btnToLookup.UseVisualStyleBackColor = false;
            this.btnToLookup.Click += new System.EventHandler(this.btnToLookup_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(871, 360);
            this.Controls.Add(this.btnToLookup);
            this.Controls.Add(this.btnQueryDTintoDT);
            this.Controls.Add(this.btnRepeat);
            this.Controls.Add(this.btnReverse);
            this.Controls.Add(this.btnElementAtOrDefault);
            this.Controls.Add(this.btnArrayUnion);
            this.Controls.Add(this.btnSingleOrDefault);
            this.Controls.Add(this.btnFirstOrDefault);
            this.Controls.Add(this.btnUnionQueryMeth);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnThenBy);
            this.Controls.Add(this.btnFirst);
            this.Controls.Add(this.btnLast);
            this.Controls.Add(this.btnZip);
            this.Controls.Add(this.btnSingle);
            this.Controls.Add(this.btnSelectMany);
            this.Controls.Add(this.btnElementAt);
            this.Controls.Add(this.btnLastOrDefault);
            this.Controls.Add(this.lbx);
            this.Font = new System.Drawing.Font("Droid Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LINQ Via C#";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ListBox lbx;
        private System.Windows.Forms.Button btnLastOrDefault;
        private System.Windows.Forms.Button btnElementAt;
        private System.Windows.Forms.Button btnSelectMany;
        private System.Windows.Forms.Button btnSingle;
        private System.Windows.Forms.Button btnZip;
        private System.Windows.Forms.Button btnLast;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnThenBy;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Button btnUnionQueryMeth;
        private System.Windows.Forms.Button btnFirstOrDefault;
        private System.Windows.Forms.Button btnSingleOrDefault;
        private System.Windows.Forms.Button btnArrayUnion;
        private System.Windows.Forms.Button btnElementAtOrDefault;
        private System.Windows.Forms.Button btnQueryDTintoDT;
        private System.Windows.Forms.Button btnReverse;
        private System.Windows.Forms.Button btnRepeat;
        private System.Windows.Forms.Button btnToLookup;
    }
}

