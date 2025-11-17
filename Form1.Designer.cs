namespace lamp
{
    partial class LampForm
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
            components = new System.ComponentModel.Container();
            PB_Lamp = new PictureBox();
            B_TimerStartAndReset = new Button();
            TB_TimerH = new TextBox();
            L_Hour = new Label();
            TB_TimerM = new TextBox();
            L_Minute = new Label();
            TB_TimerS = new TextBox();
            L_Second = new Label();
            T_Timer = new System.Windows.Forms.Timer(components);
            L_Timer = new Label();
            B_TimerStopAndResume = new Button();
            PB_Fire = new PictureBox();
            T_FireDrawTick = new System.Windows.Forms.Timer(components);
            L_CoolTimeS = new Label();
            TB_CoolTimeS = new TextBox();
            L_CoolTimeM = new Label();
            TB_CoolTimeM = new TextBox();
            L_CoolTime = new Label();
            PB_SoundOnOff = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)PB_Lamp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PB_Fire).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PB_SoundOnOff).BeginInit();
            SuspendLayout();
            // 
            // PB_Lamp
            // 
            PB_Lamp.Anchor = AnchorStyles.None;
            PB_Lamp.BackColor = Color.Transparent;
            PB_Lamp.Image = Resource1.Tex_Lamp;
            PB_Lamp.Location = new Point(0, 0);
            PB_Lamp.Margin = new Padding(3, 4, 3, 4);
            PB_Lamp.Name = "PB_Lamp";
            PB_Lamp.Size = new Size(648, 577);
            PB_Lamp.SizeMode = PictureBoxSizeMode.Zoom;
            PB_Lamp.TabIndex = 0;
            PB_Lamp.TabStop = false;
            // 
            // B_TimerStartAndReset
            // 
            B_TimerStartAndReset.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            B_TimerStartAndReset.Font = new Font("DotGothic16", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            B_TimerStartAndReset.Location = new Point(12, 469);
            B_TimerStartAndReset.Margin = new Padding(3, 4, 3, 4);
            B_TimerStartAndReset.Name = "B_TimerStartAndReset";
            B_TimerStartAndReset.Size = new Size(113, 56);
            B_TimerStartAndReset.TabIndex = 1;
            B_TimerStartAndReset.Text = "スタート";
            B_TimerStartAndReset.UseVisualStyleBackColor = true;
            B_TimerStartAndReset.Click += B_TimerStart_Click;
            // 
            // TB_TimerH
            // 
            TB_TimerH.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TB_TimerH.Font = new Font("DotGothic16", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            TB_TimerH.Location = new Point(12, 411);
            TB_TimerH.Margin = new Padding(3, 4, 3, 4);
            TB_TimerH.Name = "TB_TimerH";
            TB_TimerH.Size = new Size(44, 38);
            TB_TimerH.TabIndex = 2;
            TB_TimerH.Text = "0";
            TB_TimerH.TextAlign = HorizontalAlignment.Center;
            // 
            // L_Hour
            // 
            L_Hour.AutoSize = true;
            L_Hour.BackColor = Color.Transparent;
            L_Hour.ForeColor = SystemColors.Control;
            L_Hour.Location = new Point(62, 432);
            L_Hour.Name = "L_Hour";
            L_Hour.Size = new Size(40, 21);
            L_Hour.TabIndex = 3;
            L_Hour.Text = "時間";
            // 
            // TB_TimerM
            // 
            TB_TimerM.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TB_TimerM.Font = new Font("DotGothic16", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            TB_TimerM.Location = new Point(108, 411);
            TB_TimerM.Margin = new Padding(3, 4, 3, 4);
            TB_TimerM.Name = "TB_TimerM";
            TB_TimerM.Size = new Size(44, 38);
            TB_TimerM.TabIndex = 4;
            TB_TimerM.Text = "0";
            TB_TimerM.TextAlign = HorizontalAlignment.Center;
            // 
            // L_Minute
            // 
            L_Minute.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            L_Minute.AutoSize = true;
            L_Minute.BackColor = Color.Transparent;
            L_Minute.ForeColor = SystemColors.Control;
            L_Minute.Location = new Point(158, 432);
            L_Minute.Name = "L_Minute";
            L_Minute.Size = new Size(25, 21);
            L_Minute.TabIndex = 5;
            L_Minute.Text = "分";
            // 
            // TB_TimerS
            // 
            TB_TimerS.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TB_TimerS.Font = new Font("DotGothic16", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            TB_TimerS.Location = new Point(203, 411);
            TB_TimerS.Margin = new Padding(3, 4, 3, 4);
            TB_TimerS.Name = "TB_TimerS";
            TB_TimerS.Size = new Size(44, 38);
            TB_TimerS.TabIndex = 6;
            TB_TimerS.Text = "0";
            TB_TimerS.TextAlign = HorizontalAlignment.Center;
            // 
            // L_Second
            // 
            L_Second.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            L_Second.AutoSize = true;
            L_Second.BackColor = Color.Transparent;
            L_Second.ForeColor = SystemColors.Control;
            L_Second.Location = new Point(253, 432);
            L_Second.Name = "L_Second";
            L_Second.Size = new Size(25, 21);
            L_Second.TabIndex = 7;
            L_Second.Text = "秒";
            // 
            // T_Timer
            // 
            T_Timer.Interval = 1000;
            T_Timer.Tick += T_Timer_Tick;
            // 
            // L_Timer
            // 
            L_Timer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            L_Timer.AutoSize = true;
            L_Timer.BackColor = Color.Transparent;
            L_Timer.FlatStyle = FlatStyle.Flat;
            L_Timer.ForeColor = SystemColors.Control;
            L_Timer.Location = new Point(12, 386);
            L_Timer.Name = "L_Timer";
            L_Timer.Size = new Size(70, 21);
            L_Timer.TabIndex = 15;
            L_Timer.Text = "タイマー";
            // 
            // B_TimerStopAndResume
            // 
            B_TimerStopAndResume.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            B_TimerStopAndResume.Enabled = false;
            B_TimerStopAndResume.Font = new Font("DotGothic16", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            B_TimerStopAndResume.Location = new Point(158, 469);
            B_TimerStopAndResume.Margin = new Padding(3, 4, 3, 4);
            B_TimerStopAndResume.Name = "B_TimerStopAndResume";
            B_TimerStopAndResume.Size = new Size(113, 56);
            B_TimerStopAndResume.TabIndex = 16;
            B_TimerStopAndResume.Text = "ストップ";
            B_TimerStopAndResume.UseVisualStyleBackColor = true;
            B_TimerStopAndResume.Click += B_TimerStopAndResume_Click;
            // 
            // PB_Fire
            // 
            PB_Fire.BackColor = Color.Transparent;
            PB_Fire.Location = new Point(253, 191);
            PB_Fire.Name = "PB_Fire";
            PB_Fire.Size = new Size(135, 150);
            PB_Fire.SizeMode = PictureBoxSizeMode.Zoom;
            PB_Fire.TabIndex = 17;
            PB_Fire.TabStop = false;
            PB_Fire.Paint += pictureBox1_Paint;
            // 
            // T_FireDrawTick
            // 
            T_FireDrawTick.Interval = 33;
            T_FireDrawTick.Tick += T_FireDrawTick_Tick;
            // 
            // L_CoolTimeS
            // 
            L_CoolTimeS.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            L_CoolTimeS.AutoSize = true;
            L_CoolTimeS.BackColor = Color.Transparent;
            L_CoolTimeS.ForeColor = SystemColors.Control;
            L_CoolTimeS.Location = new Point(253, 375);
            L_CoolTimeS.Name = "L_CoolTimeS";
            L_CoolTimeS.Size = new Size(25, 21);
            L_CoolTimeS.TabIndex = 21;
            L_CoolTimeS.Text = "秒";
            // 
            // TB_CoolTimeS
            // 
            TB_CoolTimeS.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TB_CoolTimeS.Font = new Font("DotGothic16", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            TB_CoolTimeS.Location = new Point(203, 354);
            TB_CoolTimeS.Margin = new Padding(3, 4, 3, 4);
            TB_CoolTimeS.Name = "TB_CoolTimeS";
            TB_CoolTimeS.Size = new Size(44, 38);
            TB_CoolTimeS.TabIndex = 20;
            TB_CoolTimeS.Text = "0";
            TB_CoolTimeS.TextAlign = HorizontalAlignment.Center;
            // 
            // L_CoolTimeM
            // 
            L_CoolTimeM.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            L_CoolTimeM.AutoSize = true;
            L_CoolTimeM.BackColor = Color.Transparent;
            L_CoolTimeM.ForeColor = SystemColors.Control;
            L_CoolTimeM.Location = new Point(158, 375);
            L_CoolTimeM.Name = "L_CoolTimeM";
            L_CoolTimeM.Size = new Size(25, 21);
            L_CoolTimeM.TabIndex = 19;
            L_CoolTimeM.Text = "分";
            // 
            // TB_CoolTimeM
            // 
            TB_CoolTimeM.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TB_CoolTimeM.Font = new Font("DotGothic16", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            TB_CoolTimeM.Location = new Point(108, 354);
            TB_CoolTimeM.Margin = new Padding(3, 4, 3, 4);
            TB_CoolTimeM.Name = "TB_CoolTimeM";
            TB_CoolTimeM.Size = new Size(44, 38);
            TB_CoolTimeM.TabIndex = 18;
            TB_CoolTimeM.Text = "0";
            TB_CoolTimeM.TextAlign = HorizontalAlignment.Center;
            // 
            // L_CoolTime
            // 
            L_CoolTime.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            L_CoolTime.AutoSize = true;
            L_CoolTime.BackColor = Color.Transparent;
            L_CoolTime.FlatStyle = FlatStyle.Flat;
            L_CoolTime.ForeColor = SystemColors.Control;
            L_CoolTime.Location = new Point(12, 329);
            L_CoolTime.Name = "L_CoolTime";
            L_CoolTime.Size = new Size(100, 21);
            L_CoolTime.TabIndex = 22;
            L_CoolTime.Text = "クールタイム";
            // 
            // PB_SoundOnOff
            // 
            PB_SoundOnOff.BackColor = Color.Transparent;
            PB_SoundOnOff.Image = Resource1.Tex_SoundOnV2;
            PB_SoundOnOff.Location = new Point(12, 12);
            PB_SoundOnOff.Name = "PB_SoundOnOff";
            PB_SoundOnOff.Size = new Size(70, 70);
            PB_SoundOnOff.SizeMode = PictureBoxSizeMode.Zoom;
            PB_SoundOnOff.TabIndex = 23;
            PB_SoundOnOff.TabStop = false;
            PB_SoundOnOff.Click += PB_SoundOnOff_Click;
            // 
            // LampForm
            // 
            AutoScaleDimensions = new SizeF(7F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            BackgroundImage = Resource1.Tex_Background;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(477, 609);
            Controls.Add(PB_SoundOnOff);
            Controls.Add(L_CoolTime);
            Controls.Add(L_CoolTimeS);
            Controls.Add(TB_CoolTimeS);
            Controls.Add(L_CoolTimeM);
            Controls.Add(TB_CoolTimeM);
            Controls.Add(PB_Fire);
            Controls.Add(B_TimerStopAndResume);
            Controls.Add(L_Timer);
            Controls.Add(L_Second);
            Controls.Add(TB_TimerS);
            Controls.Add(L_Minute);
            Controls.Add(TB_TimerM);
            Controls.Add(L_Hour);
            Controls.Add(TB_TimerH);
            Controls.Add(B_TimerStartAndReset);
            Controls.Add(PB_Lamp);
            Font = new Font("DotGothic16", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "LampForm";
            Text = "Lamp.";
            FormClosed += LampForm_FormClosed;
            Load += LampForm_Load;
            ((System.ComponentModel.ISupportInitialize)PB_Lamp).EndInit();
            ((System.ComponentModel.ISupportInitialize)PB_Fire).EndInit();
            ((System.ComponentModel.ISupportInitialize)PB_SoundOnOff).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox PB_Lamp;
        private Button B_TimerStartAndReset;
        private TextBox TB_TimerH;
        private Label L_Hour;
        private TextBox TB_TimerM;
        private Label L_Minute;
        private TextBox TB_TimerS;
        private Label L_Second;
        private System.Windows.Forms.Timer T_Timer;
        private Label L_Timer;
        private Button B_TimerStopAndResume;
        private PictureBox PB_Fire;
        private System.Windows.Forms.Timer T_FireDrawTick;
        private Label L_CoolTimeS;
        private TextBox TB_CoolTimeS;
        private Label L_CoolTimeM;
        private TextBox TB_CoolTimeM;
        private Label L_CoolTime;
        private PictureBox PB_SoundOnOff;
    }
}
