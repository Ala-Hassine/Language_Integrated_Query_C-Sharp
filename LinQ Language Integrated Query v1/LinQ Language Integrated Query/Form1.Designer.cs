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
            this.btnAllData = new System.Windows.Forms.Button();
            this.btnWhere = new System.Windows.Forms.Button();
            this.btnOrderBy = new System.Windows.Forms.Button();
            this.btnGroupBy = new System.Windows.Forms.Button();
            this.btnNestedQuery = new System.Windows.Forms.Button();
            this.btnJoin = new System.Windows.Forms.Button();
            this.btnJoinInto = new System.Windows.Forms.Button();
            this.btnDistinct = new System.Windows.Forms.Button();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnSum = new System.Windows.Forms.Button();
            this.btnLambda = new System.Windows.Forms.Button();
            this.btnDataSet = new System.Windows.Forms.Button();
            this.btnAliasAllData = new System.Windows.Forms.Button();
            this.btnMax = new System.Windows.Forms.Button();
            this.btnMin = new System.Windows.Forms.Button();
            this.btnAvg = new System.Windows.Forms.Button();
            this.btnLength = new System.Windows.Forms.Button();
            this.btnEqual = new System.Windows.Forms.Button();
            this.btnAllAny = new System.Windows.Forms.Button();
            this.btnContain = new System.Windows.Forms.Button();
            this.btnSkip = new System.Windows.Forms.Button();
            this.btnToList = new System.Windows.Forms.Button();
            this.btnOfType = new System.Windows.Forms.Button();
            this.btnRange = new System.Windows.Forms.Button();
            this.btnLet = new System.Windows.Forms.Button();
            this.btnTake = new System.Windows.Forms.Button();
            this.btnCompound = new System.Windows.Forms.Button();
            this.btnSkipWhile = new System.Windows.Forms.Button();
            this.btnRestriction = new System.Windows.Forms.Button();
            this.btnProjection = new System.Windows.Forms.Button();
            this.btnDefaultIfEmpty = new System.Windows.Forms.Button();
            this.btnDeferredQuery = new System.Windows.Forms.Button();
            this.btnInterExcept = new System.Windows.Forms.Button();
            this.btnTakeWhile = new System.Windows.Forms.Button();
            this.btnAggregate = new System.Windows.Forms.Button();
            this.btnSequenceEqual = new System.Windows.Forms.Button();
            this.btnToDictionary = new System.Windows.Forms.Button();
            this.btnAnonymous = new System.Windows.Forms.Button();
            this.btnConcat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbx
            // 
            this.lbx.Font = new System.Drawing.Font("Droid Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbx.FormattingEnabled = true;
            this.lbx.ItemHeight = 19;
            this.lbx.Location = new System.Drawing.Point(11, 10);
            this.lbx.Name = "lbx";
            this.lbx.Size = new System.Drawing.Size(272, 308);
            this.lbx.TabIndex = 0;
            // 
            // btnAllData
            // 
            this.btnAllData.Location = new System.Drawing.Point(289, 10);
            this.btnAllData.Name = "btnAllData";
            this.btnAllData.Size = new System.Drawing.Size(132, 33);
            this.btnAllData.TabIndex = 1;
            this.btnAllData.Text = "All Data";
            this.btnAllData.UseVisualStyleBackColor = true;
            this.btnAllData.Click += new System.EventHandler(this.btnAllData_Click);
            // 
            // btnWhere
            // 
            this.btnWhere.Location = new System.Drawing.Point(289, 49);
            this.btnWhere.Name = "btnWhere";
            this.btnWhere.Size = new System.Drawing.Size(132, 33);
            this.btnWhere.TabIndex = 2;
            this.btnWhere.Text = "Where";
            this.btnWhere.UseVisualStyleBackColor = true;
            this.btnWhere.Click += new System.EventHandler(this.btnWhere_Click);
            // 
            // btnOrderBy
            // 
            this.btnOrderBy.Location = new System.Drawing.Point(289, 88);
            this.btnOrderBy.Name = "btnOrderBy";
            this.btnOrderBy.Size = new System.Drawing.Size(132, 33);
            this.btnOrderBy.TabIndex = 3;
            this.btnOrderBy.Text = "Order By";
            this.btnOrderBy.UseVisualStyleBackColor = true;
            this.btnOrderBy.Click += new System.EventHandler(this.btnOrderBy_Click);
            // 
            // btnGroupBy
            // 
            this.btnGroupBy.Location = new System.Drawing.Point(289, 127);
            this.btnGroupBy.Name = "btnGroupBy";
            this.btnGroupBy.Size = new System.Drawing.Size(132, 33);
            this.btnGroupBy.TabIndex = 4;
            this.btnGroupBy.Text = "Group By";
            this.btnGroupBy.UseVisualStyleBackColor = true;
            this.btnGroupBy.Click += new System.EventHandler(this.btnGroupBy_Click);
            // 
            // btnNestedQuery
            // 
            this.btnNestedQuery.Location = new System.Drawing.Point(289, 166);
            this.btnNestedQuery.Name = "btnNestedQuery";
            this.btnNestedQuery.Size = new System.Drawing.Size(132, 33);
            this.btnNestedQuery.TabIndex = 5;
            this.btnNestedQuery.Text = "Nested Query";
            this.btnNestedQuery.UseVisualStyleBackColor = true;
            this.btnNestedQuery.Click += new System.EventHandler(this.btnNestedQuery_Click);
            // 
            // btnJoin
            // 
            this.btnJoin.Location = new System.Drawing.Point(289, 205);
            this.btnJoin.Name = "btnJoin";
            this.btnJoin.Size = new System.Drawing.Size(132, 33);
            this.btnJoin.TabIndex = 6;
            this.btnJoin.Text = "Join";
            this.btnJoin.UseVisualStyleBackColor = true;
            this.btnJoin.Click += new System.EventHandler(this.btnJoin_Click);
            // 
            // btnJoinInto
            // 
            this.btnJoinInto.Location = new System.Drawing.Point(289, 244);
            this.btnJoinInto.Name = "btnJoinInto";
            this.btnJoinInto.Size = new System.Drawing.Size(132, 33);
            this.btnJoinInto.TabIndex = 7;
            this.btnJoinInto.Text = "Join Into";
            this.btnJoinInto.UseVisualStyleBackColor = true;
            this.btnJoinInto.Click += new System.EventHandler(this.btnJoinInto_Click);
            // 
            // btnDistinct
            // 
            this.btnDistinct.Location = new System.Drawing.Point(289, 283);
            this.btnDistinct.Name = "btnDistinct";
            this.btnDistinct.Size = new System.Drawing.Size(132, 33);
            this.btnDistinct.TabIndex = 8;
            this.btnDistinct.Text = "Distinct";
            this.btnDistinct.UseVisualStyleBackColor = true;
            this.btnDistinct.Click += new System.EventHandler(this.btnDistinct_Click);
            // 
            // lblCount
            // 
            this.lblCount.BackColor = System.Drawing.Color.Navy;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCount.ForeColor = System.Drawing.Color.White;
            this.lblCount.Location = new System.Drawing.Point(12, 322);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(271, 31);
            this.lblCount.TabIndex = 9;
            this.lblCount.Text = "Count";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSum
            // 
            this.btnSum.Location = new System.Drawing.Point(289, 322);
            this.btnSum.Name = "btnSum";
            this.btnSum.Size = new System.Drawing.Size(132, 33);
            this.btnSum.TabIndex = 10;
            this.btnSum.Text = "Sum";
            this.btnSum.UseVisualStyleBackColor = true;
            this.btnSum.Click += new System.EventHandler(this.btnSum_Click);
            // 
            // btnLambda
            // 
            this.btnLambda.Location = new System.Drawing.Point(427, 10);
            this.btnLambda.Name = "btnLambda";
            this.btnLambda.Size = new System.Drawing.Size(132, 33);
            this.btnLambda.TabIndex = 11;
            this.btnLambda.Text = "Lambda";
            this.btnLambda.UseVisualStyleBackColor = true;
            this.btnLambda.Click += new System.EventHandler(this.btnLambda_Click);
            // 
            // btnDataSet
            // 
            this.btnDataSet.Location = new System.Drawing.Point(427, 49);
            this.btnDataSet.Name = "btnDataSet";
            this.btnDataSet.Size = new System.Drawing.Size(132, 33);
            this.btnDataSet.TabIndex = 12;
            this.btnDataSet.Text = "From DataSet";
            this.btnDataSet.UseVisualStyleBackColor = true;
            this.btnDataSet.Click += new System.EventHandler(this.btnDataSet_Click);
            // 
            // btnAliasAllData
            // 
            this.btnAliasAllData.Location = new System.Drawing.Point(427, 88);
            this.btnAliasAllData.Name = "btnAliasAllData";
            this.btnAliasAllData.Size = new System.Drawing.Size(132, 33);
            this.btnAliasAllData.TabIndex = 13;
            this.btnAliasAllData.Text = "Alias All Data";
            this.btnAliasAllData.UseVisualStyleBackColor = true;
            this.btnAliasAllData.Click += new System.EventHandler(this.btnAliasAllData_Click);
            // 
            // btnMax
            // 
            this.btnMax.Location = new System.Drawing.Point(427, 127);
            this.btnMax.Name = "btnMax";
            this.btnMax.Size = new System.Drawing.Size(63, 33);
            this.btnMax.TabIndex = 14;
            this.btnMax.Text = "Max";
            this.btnMax.UseVisualStyleBackColor = true;
            this.btnMax.Click += new System.EventHandler(this.btnMax_Click);
            // 
            // btnMin
            // 
            this.btnMin.Location = new System.Drawing.Point(496, 127);
            this.btnMin.Name = "btnMin";
            this.btnMin.Size = new System.Drawing.Size(63, 33);
            this.btnMin.TabIndex = 15;
            this.btnMin.Text = "Min";
            this.btnMin.UseVisualStyleBackColor = true;
            this.btnMin.Click += new System.EventHandler(this.btnMin_Click);
            // 
            // btnAvg
            // 
            this.btnAvg.Location = new System.Drawing.Point(427, 166);
            this.btnAvg.Name = "btnAvg";
            this.btnAvg.Size = new System.Drawing.Size(132, 33);
            this.btnAvg.TabIndex = 16;
            this.btnAvg.Text = "Averge";
            this.btnAvg.UseVisualStyleBackColor = true;
            this.btnAvg.Click += new System.EventHandler(this.btnAvg_Click);
            // 
            // btnLength
            // 
            this.btnLength.Location = new System.Drawing.Point(427, 205);
            this.btnLength.Name = "btnLength";
            this.btnLength.Size = new System.Drawing.Size(132, 33);
            this.btnLength.TabIndex = 17;
            this.btnLength.Text = "Length";
            this.btnLength.UseVisualStyleBackColor = true;
            this.btnLength.Click += new System.EventHandler(this.btnLength_Click);
            // 
            // btnEqual
            // 
            this.btnEqual.Location = new System.Drawing.Point(427, 244);
            this.btnEqual.Name = "btnEqual";
            this.btnEqual.Size = new System.Drawing.Size(132, 33);
            this.btnEqual.TabIndex = 18;
            this.btnEqual.Text = "Equal";
            this.btnEqual.UseVisualStyleBackColor = true;
            this.btnEqual.Click += new System.EventHandler(this.btnEqual_Click);
            // 
            // btnAllAny
            // 
            this.btnAllAny.Location = new System.Drawing.Point(427, 283);
            this.btnAllAny.Name = "btnAllAny";
            this.btnAllAny.Size = new System.Drawing.Size(132, 33);
            this.btnAllAny.TabIndex = 19;
            this.btnAllAny.Text = "All && Any";
            this.btnAllAny.UseVisualStyleBackColor = true;
            this.btnAllAny.Click += new System.EventHandler(this.btnAllAny_Click);
            // 
            // btnContain
            // 
            this.btnContain.Location = new System.Drawing.Point(427, 322);
            this.btnContain.Name = "btnContain";
            this.btnContain.Size = new System.Drawing.Size(132, 33);
            this.btnContain.TabIndex = 20;
            this.btnContain.Text = "Contain";
            this.btnContain.UseVisualStyleBackColor = true;
            this.btnContain.Click += new System.EventHandler(this.btnContain_Click);
            // 
            // btnSkip
            // 
            this.btnSkip.Location = new System.Drawing.Point(565, 10);
            this.btnSkip.Name = "btnSkip";
            this.btnSkip.Size = new System.Drawing.Size(63, 33);
            this.btnSkip.TabIndex = 21;
            this.btnSkip.Text = "Skip";
            this.btnSkip.UseVisualStyleBackColor = true;
            this.btnSkip.Click += new System.EventHandler(this.btnSkip_Click);
            // 
            // btnToList
            // 
            this.btnToList.Location = new System.Drawing.Point(565, 49);
            this.btnToList.Name = "btnToList";
            this.btnToList.Size = new System.Drawing.Size(132, 33);
            this.btnToList.TabIndex = 22;
            this.btnToList.Text = "ToList";
            this.btnToList.UseVisualStyleBackColor = true;
            this.btnToList.Click += new System.EventHandler(this.btnToList_Click);
            // 
            // btnOfType
            // 
            this.btnOfType.Location = new System.Drawing.Point(565, 127);
            this.btnOfType.Name = "btnOfType";
            this.btnOfType.Size = new System.Drawing.Size(132, 33);
            this.btnOfType.TabIndex = 24;
            this.btnOfType.Text = "OfType";
            this.btnOfType.UseVisualStyleBackColor = true;
            this.btnOfType.Click += new System.EventHandler(this.btnOfType_Click);
            // 
            // btnRange
            // 
            this.btnRange.Location = new System.Drawing.Point(565, 88);
            this.btnRange.Name = "btnRange";
            this.btnRange.Size = new System.Drawing.Size(132, 33);
            this.btnRange.TabIndex = 23;
            this.btnRange.Text = "Range";
            this.btnRange.UseVisualStyleBackColor = true;
            this.btnRange.Click += new System.EventHandler(this.btnRange_Click);
            // 
            // btnLet
            // 
            this.btnLet.Location = new System.Drawing.Point(634, 10);
            this.btnLet.Name = "btnLet";
            this.btnLet.Size = new System.Drawing.Size(63, 33);
            this.btnLet.TabIndex = 25;
            this.btnLet.Text = "Let";
            this.btnLet.UseVisualStyleBackColor = true;
            this.btnLet.Click += new System.EventHandler(this.btnLet_Click);
            // 
            // btnTake
            // 
            this.btnTake.Location = new System.Drawing.Point(565, 244);
            this.btnTake.Name = "btnTake";
            this.btnTake.Size = new System.Drawing.Size(132, 33);
            this.btnTake.TabIndex = 28;
            this.btnTake.Text = "Take";
            this.btnTake.UseVisualStyleBackColor = true;
            this.btnTake.Click += new System.EventHandler(this.btnTake_Click);
            // 
            // btnCompound
            // 
            this.btnCompound.Location = new System.Drawing.Point(565, 205);
            this.btnCompound.Name = "btnCompound";
            this.btnCompound.Size = new System.Drawing.Size(132, 33);
            this.btnCompound.TabIndex = 27;
            this.btnCompound.Text = "Compound";
            this.btnCompound.UseVisualStyleBackColor = true;
            this.btnCompound.Click += new System.EventHandler(this.btnCompound_Click);
            // 
            // btnSkipWhile
            // 
            this.btnSkipWhile.Location = new System.Drawing.Point(565, 166);
            this.btnSkipWhile.Name = "btnSkipWhile";
            this.btnSkipWhile.Size = new System.Drawing.Size(132, 33);
            this.btnSkipWhile.TabIndex = 26;
            this.btnSkipWhile.Text = "SkipWhile";
            this.btnSkipWhile.UseVisualStyleBackColor = true;
            this.btnSkipWhile.Click += new System.EventHandler(this.btnSkipWhile_Click);
            // 
            // btnRestriction
            // 
            this.btnRestriction.Location = new System.Drawing.Point(565, 283);
            this.btnRestriction.Name = "btnRestriction";
            this.btnRestriction.Size = new System.Drawing.Size(132, 33);
            this.btnRestriction.TabIndex = 29;
            this.btnRestriction.Text = "Restriction";
            this.btnRestriction.UseVisualStyleBackColor = true;
            this.btnRestriction.Click += new System.EventHandler(this.btnRestriction_Click);
            // 
            // btnProjection
            // 
            this.btnProjection.Location = new System.Drawing.Point(565, 322);
            this.btnProjection.Name = "btnProjection";
            this.btnProjection.Size = new System.Drawing.Size(132, 33);
            this.btnProjection.TabIndex = 30;
            this.btnProjection.Text = "Projection";
            this.btnProjection.UseVisualStyleBackColor = true;
            this.btnProjection.Click += new System.EventHandler(this.btnProjection_Click);
            // 
            // btnDefaultIfEmpty
            // 
            this.btnDefaultIfEmpty.Location = new System.Drawing.Point(703, 322);
            this.btnDefaultIfEmpty.Name = "btnDefaultIfEmpty";
            this.btnDefaultIfEmpty.Size = new System.Drawing.Size(132, 33);
            this.btnDefaultIfEmpty.TabIndex = 39;
            this.btnDefaultIfEmpty.Text = "DefaultIfEmp";
            this.btnDefaultIfEmpty.UseVisualStyleBackColor = true;
            this.btnDefaultIfEmpty.Click += new System.EventHandler(this.btnDefaultIfEmpty_Click);
            // 
            // btnDeferredQuery
            // 
            this.btnDeferredQuery.Location = new System.Drawing.Point(703, 283);
            this.btnDeferredQuery.Name = "btnDeferredQuery";
            this.btnDeferredQuery.Size = new System.Drawing.Size(132, 33);
            this.btnDeferredQuery.TabIndex = 38;
            this.btnDeferredQuery.Text = "Deferr Query";
            this.btnDeferredQuery.UseVisualStyleBackColor = true;
            this.btnDeferredQuery.Click += new System.EventHandler(this.btnDeferredQuery_Click);
            // 
            // btnInterExcept
            // 
            this.btnInterExcept.Location = new System.Drawing.Point(703, 244);
            this.btnInterExcept.Name = "btnInterExcept";
            this.btnInterExcept.Size = new System.Drawing.Size(132, 33);
            this.btnInterExcept.TabIndex = 37;
            this.btnInterExcept.Text = "Inter&&Except";
            this.btnInterExcept.UseVisualStyleBackColor = true;
            this.btnInterExcept.Click += new System.EventHandler(this.btnInterExcept_Click);
            // 
            // btnTakeWhile
            // 
            this.btnTakeWhile.Location = new System.Drawing.Point(703, 205);
            this.btnTakeWhile.Name = "btnTakeWhile";
            this.btnTakeWhile.Size = new System.Drawing.Size(132, 33);
            this.btnTakeWhile.TabIndex = 36;
            this.btnTakeWhile.Text = "TakeWhile";
            this.btnTakeWhile.UseVisualStyleBackColor = true;
            this.btnTakeWhile.Click += new System.EventHandler(this.btnTakeWhile_Click);
            // 
            // btnAggregate
            // 
            this.btnAggregate.Location = new System.Drawing.Point(703, 166);
            this.btnAggregate.Name = "btnAggregate";
            this.btnAggregate.Size = new System.Drawing.Size(132, 33);
            this.btnAggregate.TabIndex = 35;
            this.btnAggregate.Text = "Aggregate";
            this.btnAggregate.UseVisualStyleBackColor = true;
            this.btnAggregate.Click += new System.EventHandler(this.btnAggregate_Click);
            // 
            // btnSequenceEqual
            // 
            this.btnSequenceEqual.Location = new System.Drawing.Point(703, 127);
            this.btnSequenceEqual.Name = "btnSequenceEqual";
            this.btnSequenceEqual.Size = new System.Drawing.Size(132, 33);
            this.btnSequenceEqual.TabIndex = 34;
            this.btnSequenceEqual.Text = "Seq Equal";
            this.btnSequenceEqual.UseVisualStyleBackColor = true;
            this.btnSequenceEqual.Click += new System.EventHandler(this.btnSequenceEqual_Click);
            // 
            // btnToDictionary
            // 
            this.btnToDictionary.Location = new System.Drawing.Point(703, 88);
            this.btnToDictionary.Name = "btnToDictionary";
            this.btnToDictionary.Size = new System.Drawing.Size(132, 33);
            this.btnToDictionary.TabIndex = 33;
            this.btnToDictionary.Text = "ToDictionary";
            this.btnToDictionary.UseVisualStyleBackColor = true;
            this.btnToDictionary.Click += new System.EventHandler(this.btnToDictionary_Click);
            // 
            // btnAnonymous
            // 
            this.btnAnonymous.Location = new System.Drawing.Point(703, 49);
            this.btnAnonymous.Name = "btnAnonymous";
            this.btnAnonymous.Size = new System.Drawing.Size(132, 33);
            this.btnAnonymous.TabIndex = 32;
            this.btnAnonymous.Text = "Anonymous";
            this.btnAnonymous.UseVisualStyleBackColor = true;
            this.btnAnonymous.Click += new System.EventHandler(this.btnAnonymous_Click);
            // 
            // btnConcat
            // 
            this.btnConcat.Location = new System.Drawing.Point(703, 10);
            this.btnConcat.Name = "btnConcat";
            this.btnConcat.Size = new System.Drawing.Size(132, 33);
            this.btnConcat.TabIndex = 31;
            this.btnConcat.Text = "Concat";
            this.btnConcat.UseVisualStyleBackColor = true;
            this.btnConcat.Click += new System.EventHandler(this.btnConcat_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(843, 360);
            this.Controls.Add(this.btnDefaultIfEmpty);
            this.Controls.Add(this.btnDeferredQuery);
            this.Controls.Add(this.btnInterExcept);
            this.Controls.Add(this.btnTakeWhile);
            this.Controls.Add(this.btnAggregate);
            this.Controls.Add(this.btnSequenceEqual);
            this.Controls.Add(this.btnToDictionary);
            this.Controls.Add(this.btnAnonymous);
            this.Controls.Add(this.btnConcat);
            this.Controls.Add(this.btnProjection);
            this.Controls.Add(this.btnRestriction);
            this.Controls.Add(this.btnTake);
            this.Controls.Add(this.btnCompound);
            this.Controls.Add(this.btnSkipWhile);
            this.Controls.Add(this.btnLet);
            this.Controls.Add(this.btnOfType);
            this.Controls.Add(this.btnRange);
            this.Controls.Add(this.btnToList);
            this.Controls.Add(this.btnSkip);
            this.Controls.Add(this.btnContain);
            this.Controls.Add(this.btnAllAny);
            this.Controls.Add(this.btnEqual);
            this.Controls.Add(this.btnLength);
            this.Controls.Add(this.btnAvg);
            this.Controls.Add(this.btnMin);
            this.Controls.Add(this.btnMax);
            this.Controls.Add(this.btnAliasAllData);
            this.Controls.Add(this.btnDataSet);
            this.Controls.Add(this.btnLambda);
            this.Controls.Add(this.btnSum);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.btnDistinct);
            this.Controls.Add(this.btnJoinInto);
            this.Controls.Add(this.btnJoin);
            this.Controls.Add(this.btnNestedQuery);
            this.Controls.Add(this.btnGroupBy);
            this.Controls.Add(this.btnOrderBy);
            this.Controls.Add(this.btnWhere);
            this.Controls.Add(this.btnAllData);
            this.Controls.Add(this.lbx);
            this.Font = new System.Drawing.Font("Droid Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LINQ Via C#";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lbx;
        private System.Windows.Forms.Button btnAllData;
        private System.Windows.Forms.Button btnWhere;
        private System.Windows.Forms.Button btnOrderBy;
        private System.Windows.Forms.Button btnGroupBy;
        private System.Windows.Forms.Button btnNestedQuery;
        private System.Windows.Forms.Button btnJoin;
        private System.Windows.Forms.Button btnJoinInto;
        private System.Windows.Forms.Button btnDistinct;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnSum;
        private System.Windows.Forms.Button btnLambda;
        private System.Windows.Forms.Button btnDataSet;
        private System.Windows.Forms.Button btnAliasAllData;
        private System.Windows.Forms.Button btnMax;
        private System.Windows.Forms.Button btnMin;
        private System.Windows.Forms.Button btnAvg;
        private System.Windows.Forms.Button btnLength;
        private System.Windows.Forms.Button btnEqual;
        private System.Windows.Forms.Button btnAllAny;
        private System.Windows.Forms.Button btnContain;
        private System.Windows.Forms.Button btnSkip;
        private System.Windows.Forms.Button btnToList;
        private System.Windows.Forms.Button btnOfType;
        private System.Windows.Forms.Button btnRange;
        private System.Windows.Forms.Button btnLet;
        private System.Windows.Forms.Button btnTake;
        private System.Windows.Forms.Button btnCompound;
        private System.Windows.Forms.Button btnSkipWhile;
        private System.Windows.Forms.Button btnRestriction;
        private System.Windows.Forms.Button btnProjection;
        private System.Windows.Forms.Button btnDefaultIfEmpty;
        private System.Windows.Forms.Button btnDeferredQuery;
        private System.Windows.Forms.Button btnInterExcept;
        private System.Windows.Forms.Button btnTakeWhile;
        private System.Windows.Forms.Button btnAggregate;
        private System.Windows.Forms.Button btnSequenceEqual;
        private System.Windows.Forms.Button btnToDictionary;
        private System.Windows.Forms.Button btnAnonymous;
        private System.Windows.Forms.Button btnConcat;
    }
}

