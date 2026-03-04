namespace ultraCalendarCombo_drawfilter
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            Infragistics.Win.UltraWinSchedule.CalendarCombo.DateButton dateButton1 = new Infragistics.Win.UltraWinSchedule.CalendarCombo.DateButton();
            Infragistics.Win.UltraWinSchedule.CalendarCombo.DateButton dateButton2 = new Infragistics.Win.UltraWinSchedule.CalendarCombo.DateButton();
            ultraCalendarCombo1 = new Infragistics.Win.UltraWinSchedule.UltraCalendarCombo();
            ultraCalendarCombo2 = new Infragistics.Win.UltraWinSchedule.UltraCalendarCombo();
            labelCustom = new Label();
            labelNormal = new Label();
            ((System.ComponentModel.ISupportInitialize)ultraCalendarCombo1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ultraCalendarCombo2).BeginInit();
            SuspendLayout();
            //
            // labelCustom
            //
            labelCustom.AutoSize = true;
            labelCustom.Location = new Point(100, 30);
            labelCustom.Name = "labelCustom";
            labelCustom.Size = new Size(151, 20);
            labelCustom.Text = "カスタム DrawFilter あり";
            //
            // ultraCalendarCombo1（カスタム DrawFilter あり）
            //
            ultraCalendarCombo1.DateButtons.Add(dateButton1);
            ultraCalendarCombo1.Location = new Point(100, 60);
            ultraCalendarCombo1.Name = "ultraCalendarCombo1";
            ultraCalendarCombo1.NonAutoSizeHeight = 0;
            ultraCalendarCombo1.Size = new Size(151, 26);
            ultraCalendarCombo1.TabIndex = 0;
            //
            // labelNormal
            //
            labelNormal.AutoSize = true;
            labelNormal.Location = new Point(400, 30);
            labelNormal.Name = "labelNormal";
            labelNormal.Size = new Size(100, 20);
            labelNormal.Text = "ノーマル（DrawFilter なし）";
            //
            // ultraCalendarCombo2（ノーマル）
            //
            ultraCalendarCombo2.DateButtons.Add(dateButton2);
            ultraCalendarCombo2.Location = new Point(400, 60);
            ultraCalendarCombo2.Name = "ultraCalendarCombo2";
            ultraCalendarCombo2.NonAutoSizeHeight = 0;
            ultraCalendarCombo2.Size = new Size(151, 26);
            ultraCalendarCombo2.TabIndex = 1;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 400);
            Controls.Add(labelCustom);
            Controls.Add(ultraCalendarCombo1);
            Controls.Add(labelNormal);
            Controls.Add(ultraCalendarCombo2);
            Name = "Form1";
            Text = "DrawFilter 比較";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)ultraCalendarCombo1).EndInit();
            ((System.ComponentModel.ISupportInitialize)ultraCalendarCombo2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Infragistics.Win.UltraWinSchedule.UltraCalendarCombo ultraCalendarCombo1;
        private Infragistics.Win.UltraWinSchedule.UltraCalendarCombo ultraCalendarCombo2;
        private Label labelCustom;
        private Label labelNormal;
    }
}
