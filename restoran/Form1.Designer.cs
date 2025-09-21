namespace restoran
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.TabControl = new System.Windows.Forms.TabControl();
            this.tabPageDishes = new System.Windows.Forms.TabPage();
            this.tabPageOrders1 = new System.Windows.Forms.TabPage();
            this.tabPageQuery = new System.Windows.Forms.TabPage();
            this.tabPageStoredProc = new System.Windows.Forms.TabPage();
            this.dataGridViewDishes = new System.Windows.Forms.DataGridView();
            this.buttonAddDish = new System.Windows.Forms.Button();
            this.buttonDeleteDish = new System.Windows.Forms.Button();
            this.buttonSaveDishes = new System.Windows.Forms.Button();
            this.dataGridViewOrders = new System.Windows.Forms.DataGridView();
            this.dataGridViewOrderDetails = new System.Windows.Forms.DataGridView();
            this.buttonSaveOrders = new System.Windows.Forms.Button();
            this.buttonAddOrder = new System.Windows.Forms.Button();
            this.buttonDeleteOrders = new System.Windows.Forms.Button();
            this.dataGridViewQuery = new System.Windows.Forms.DataGridView();
            this.buttonLoadQuery = new System.Windows.Forms.Button();
            this.dataGridViewReport = new System.Windows.Forms.DataGridView();
            this.dateTimePickerStart = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerEnd = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.Lable2 = new System.Windows.Forms.Label();
            this.buttonGenerateReport = new System.Windows.Forms.Button();
            this.TabControl.SuspendLayout();
            this.tabPageDishes.SuspendLayout();
            this.tabPageOrders1.SuspendLayout();
            this.tabPageQuery.SuspendLayout();
            this.tabPageStoredProc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDishes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrderDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewQuery)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReport)).BeginInit();
            this.SuspendLayout();
            // 
            // TabControl
            // 
            this.TabControl.Controls.Add(this.tabPageDishes);
            this.TabControl.Controls.Add(this.tabPageOrders1);
            this.TabControl.Controls.Add(this.tabPageQuery);
            this.TabControl.Controls.Add(this.tabPageStoredProc);
            this.TabControl.Location = new System.Drawing.Point(0, 3);
            this.TabControl.Name = "TabControl";
            this.TabControl.SelectedIndex = 0;
            this.TabControl.Size = new System.Drawing.Size(743, 435);
            this.TabControl.TabIndex = 0;
            // 
            // tabPageDishes
            // 
            this.tabPageDishes.Controls.Add(this.buttonSaveDishes);
            this.tabPageDishes.Controls.Add(this.buttonDeleteDish);
            this.tabPageDishes.Controls.Add(this.buttonAddDish);
            this.tabPageDishes.Controls.Add(this.dataGridViewDishes);
            this.tabPageDishes.Location = new System.Drawing.Point(4, 29);
            this.tabPageDishes.Name = "tabPageDishes";
            this.tabPageDishes.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageDishes.Size = new System.Drawing.Size(735, 402);
            this.tabPageDishes.TabIndex = 0;
            this.tabPageDishes.Text = "Блюда";
            this.tabPageDishes.UseVisualStyleBackColor = true;
            // 
            // tabPageOrders1
            // 
            this.tabPageOrders1.Controls.Add(this.buttonDeleteOrders);
            this.tabPageOrders1.Controls.Add(this.buttonAddOrder);
            this.tabPageOrders1.Controls.Add(this.buttonSaveOrders);
            this.tabPageOrders1.Controls.Add(this.dataGridViewOrderDetails);
            this.tabPageOrders1.Controls.Add(this.dataGridViewOrders);
            this.tabPageOrders1.Location = new System.Drawing.Point(4, 29);
            this.tabPageOrders1.Name = "tabPageOrders1";
            this.tabPageOrders1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageOrders1.Size = new System.Drawing.Size(735, 402);
            this.tabPageOrders1.TabIndex = 1;
            this.tabPageOrders1.Text = "Заказы";
            this.tabPageOrders1.UseVisualStyleBackColor = true;
            // 
            // tabPageQuery
            // 
            this.tabPageQuery.Controls.Add(this.buttonLoadQuery);
            this.tabPageQuery.Controls.Add(this.dataGridViewQuery);
            this.tabPageQuery.Location = new System.Drawing.Point(4, 29);
            this.tabPageQuery.Name = "tabPageQuery";
            this.tabPageQuery.Size = new System.Drawing.Size(735, 402);
            this.tabPageQuery.TabIndex = 2;
            this.tabPageQuery.Text = "Отчет: популярные блюда";
            this.tabPageQuery.UseVisualStyleBackColor = true;
            // 
            // tabPageStoredProc
            // 
            this.tabPageStoredProc.Controls.Add(this.buttonGenerateReport);
            this.tabPageStoredProc.Controls.Add(this.Lable2);
            this.tabPageStoredProc.Controls.Add(this.label1);
            this.tabPageStoredProc.Controls.Add(this.dateTimePickerEnd);
            this.tabPageStoredProc.Controls.Add(this.dateTimePickerStart);
            this.tabPageStoredProc.Controls.Add(this.dataGridViewReport);
            this.tabPageStoredProc.Location = new System.Drawing.Point(4, 29);
            this.tabPageStoredProc.Name = "tabPageStoredProc";
            this.tabPageStoredProc.Size = new System.Drawing.Size(735, 402);
            this.tabPageStoredProc.TabIndex = 3;
            this.tabPageStoredProc.Text = "Отчет: заказы за период";
            this.tabPageStoredProc.UseVisualStyleBackColor = true;
            this.tabPageStoredProc.Click += new System.EventHandler(this.tabPageStoredProc_Click);
            // 
            // dataGridViewDishes
            // 
            this.dataGridViewDishes.BackgroundColor = System.Drawing.Color.LavenderBlush;
            this.dataGridViewDishes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDishes.Location = new System.Drawing.Point(6, 3);
            this.dataGridViewDishes.Name = "dataGridViewDishes";
            this.dataGridViewDishes.RowHeadersWidth = 62;
            this.dataGridViewDishes.RowTemplate.Height = 28;
            this.dataGridViewDishes.Size = new System.Drawing.Size(707, 382);
            this.dataGridViewDishes.TabIndex = 0;
            this.dataGridViewDishes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            // 
            // buttonAddDish
            // 
            this.buttonAddDish.Location = new System.Drawing.Point(67, 321);
            this.buttonAddDish.Name = "buttonAddDish";
            this.buttonAddDish.Size = new System.Drawing.Size(112, 47);
            this.buttonAddDish.TabIndex = 1;
            this.buttonAddDish.Text = "Добавить";
            this.buttonAddDish.UseVisualStyleBackColor = true;
            this.buttonAddDish.Click += new System.EventHandler(this.buttonAddDish_Click);
            // 
            // buttonDeleteDish
            // 
            this.buttonDeleteDish.Location = new System.Drawing.Point(431, 321);
            this.buttonDeleteDish.Name = "buttonDeleteDish";
            this.buttonDeleteDish.Size = new System.Drawing.Size(112, 47);
            this.buttonDeleteDish.TabIndex = 2;
            this.buttonDeleteDish.Text = "Удалить";
            this.buttonDeleteDish.UseVisualStyleBackColor = true;
            this.buttonDeleteDish.Click += new System.EventHandler(this.buttonDeleteDish_Click);
            // 
            // buttonSaveDishes
            // 
            this.buttonSaveDishes.Location = new System.Drawing.Point(244, 321);
            this.buttonSaveDishes.Name = "buttonSaveDishes";
            this.buttonSaveDishes.Size = new System.Drawing.Size(112, 47);
            this.buttonSaveDishes.TabIndex = 3;
            this.buttonSaveDishes.Text = "Сохранить";
            this.buttonSaveDishes.UseVisualStyleBackColor = true;
            this.buttonSaveDishes.Click += new System.EventHandler(this.buttonSaveDishes_Click);
            // 
            // dataGridViewOrders
            // 
            this.dataGridViewOrders.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.dataGridViewOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOrders.Location = new System.Drawing.Point(6, 3);
            this.dataGridViewOrders.Name = "dataGridViewOrders";
            this.dataGridViewOrders.RowHeadersWidth = 62;
            this.dataGridViewOrders.RowTemplate.Height = 28;
            this.dataGridViewOrders.Size = new System.Drawing.Size(689, 116);
            this.dataGridViewOrders.TabIndex = 0;
            this.dataGridViewOrders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Заказы_CellContentClick);
            // 
            // dataGridViewOrderDetails
            // 
            this.dataGridViewOrderDetails.BackgroundColor = System.Drawing.Color.PaleGreen;
            this.dataGridViewOrderDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOrderDetails.Location = new System.Drawing.Point(6, 132);
            this.dataGridViewOrderDetails.Name = "dataGridViewOrderDetails";
            this.dataGridViewOrderDetails.RowHeadersWidth = 62;
            this.dataGridViewOrderDetails.RowTemplate.Height = 28;
            this.dataGridViewOrderDetails.Size = new System.Drawing.Size(689, 150);
            this.dataGridViewOrderDetails.TabIndex = 1;
            // 
            // buttonSaveOrders
            // 
            this.buttonSaveOrders.AccessibleName = "z";
            this.buttonSaveOrders.Location = new System.Drawing.Point(118, 309);
            this.buttonSaveOrders.Name = "buttonSaveOrders";
            this.buttonSaveOrders.Size = new System.Drawing.Size(143, 50);
            this.buttonSaveOrders.TabIndex = 2;
            this.buttonSaveOrders.Text = "Сохранить";
            this.buttonSaveOrders.UseVisualStyleBackColor = true;
            // 
            // buttonAddOrder
            // 
            this.buttonAddOrder.Location = new System.Drawing.Point(267, 309);
            this.buttonAddOrder.Name = "buttonAddOrder";
            this.buttonAddOrder.Size = new System.Drawing.Size(143, 50);
            this.buttonAddOrder.TabIndex = 3;
            this.buttonAddOrder.Text = "Добавить";
            this.buttonAddOrder.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteOrders
            // 
            this.buttonDeleteOrders.Location = new System.Drawing.Point(416, 309);
            this.buttonDeleteOrders.Name = "buttonDeleteOrders";
            this.buttonDeleteOrders.Size = new System.Drawing.Size(143, 50);
            this.buttonDeleteOrders.TabIndex = 4;
            this.buttonDeleteOrders.Text = "Удалить";
            this.buttonDeleteOrders.UseVisualStyleBackColor = true;
            // 
            // dataGridViewQuery
            // 
            this.dataGridViewQuery.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewQuery.Location = new System.Drawing.Point(8, 3);
            this.dataGridViewQuery.Name = "dataGridViewQuery";
            this.dataGridViewQuery.RowHeadersWidth = 62;
            this.dataGridViewQuery.RowTemplate.Height = 28;
            this.dataGridViewQuery.Size = new System.Drawing.Size(569, 263);
            this.dataGridViewQuery.TabIndex = 0;
            // 
            // buttonLoadQuery
            // 
            this.buttonLoadQuery.Location = new System.Drawing.Point(229, 66);
            this.buttonLoadQuery.Name = "buttonLoadQuery";
            this.buttonLoadQuery.Size = new System.Drawing.Size(134, 72);
            this.buttonLoadQuery.TabIndex = 1;
            this.buttonLoadQuery.Text = "Загрузить отчет";
            this.buttonLoadQuery.UseVisualStyleBackColor = true;
            // 
            // dataGridViewReport
            // 
            this.dataGridViewReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReport.Location = new System.Drawing.Point(8, 11);
            this.dataGridViewReport.Name = "dataGridViewReport";
            this.dataGridViewReport.RowHeadersWidth = 62;
            this.dataGridViewReport.RowTemplate.Height = 28;
            this.dataGridViewReport.Size = new System.Drawing.Size(484, 294);
            this.dataGridViewReport.TabIndex = 0;
            // 
            // dateTimePickerStart
            // 
            this.dateTimePickerStart.Location = new System.Drawing.Point(116, 34);
            this.dateTimePickerStart.Name = "dateTimePickerStart";
            this.dateTimePickerStart.Size = new System.Drawing.Size(200, 26);
            this.dateTimePickerStart.TabIndex = 1;
            // 
            // dateTimePickerEnd
            // 
            this.dateTimePickerEnd.Location = new System.Drawing.Point(116, 86);
            this.dateTimePickerEnd.Name = "dateTimePickerEnd";
            this.dateTimePickerEnd.Size = new System.Drawing.Size(200, 26);
            this.dateTimePickerEnd.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(56, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "C";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // Lable2
            // 
            this.Lable2.AutoSize = true;
            this.Lable2.Location = new System.Drawing.Point(56, 86);
            this.Lable2.Name = "Lable2";
            this.Lable2.Size = new System.Drawing.Size(30, 20);
            this.Lable2.TabIndex = 4;
            this.Lable2.Text = "По";
            // 
            // buttonGenerateReport
            // 
            this.buttonGenerateReport.Location = new System.Drawing.Point(116, 170);
            this.buttonGenerateReport.Name = "buttonGenerateReport";
            this.buttonGenerateReport.Size = new System.Drawing.Size(200, 65);
            this.buttonGenerateReport.TabIndex = 5;
            this.buttonGenerateReport.Text = "Сформировать отчет";
            this.buttonGenerateReport.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 467);
            this.Controls.Add(this.TabControl);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.TabControl.ResumeLayout(false);
            this.tabPageDishes.ResumeLayout(false);
            this.tabPageOrders1.ResumeLayout(false);
            this.tabPageQuery.ResumeLayout(false);
            this.tabPageStoredProc.ResumeLayout(false);
            this.tabPageStoredProc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDishes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrderDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewQuery)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReport)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl TabControl;
        private System.Windows.Forms.TabPage tabPageDishes;
        private System.Windows.Forms.TabPage tabPageOrders1;
        private System.Windows.Forms.TabPage tabPageQuery;
        private System.Windows.Forms.TabPage tabPageStoredProc;
        private System.Windows.Forms.DataGridView dataGridViewDishes;
        private System.Windows.Forms.Button buttonSaveDishes;
        private System.Windows.Forms.Button buttonDeleteDish;
        private System.Windows.Forms.Button buttonAddDish;
        private System.Windows.Forms.DataGridView dataGridViewOrders;
        private System.Windows.Forms.DataGridView dataGridViewOrderDetails;
        private System.Windows.Forms.Button buttonDeleteOrders;
        private System.Windows.Forms.Button buttonAddOrder;
        private System.Windows.Forms.Button buttonSaveOrders;
        private System.Windows.Forms.DataGridView dataGridViewQuery;
        private System.Windows.Forms.Button buttonLoadQuery;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePickerEnd;
        private System.Windows.Forms.DateTimePicker dateTimePickerStart;
        private System.Windows.Forms.DataGridView dataGridViewReport;
        private System.Windows.Forms.Label Lable2;
        private System.Windows.Forms.Button buttonGenerateReport;
    }
}

