namespace audioplayer_alpkaramanli
{
    partial class Track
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.track_name = new System.Windows.Forms.Label();
            this.track_artist = new System.Windows.Forms.Label();
            this.track_duration = new System.Windows.Forms.Label();
            this.track_tag = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // track_name
            // 
            this.track_name.AutoEllipsis = true;
            this.track_name.Location = new System.Drawing.Point(23, 10);
            this.track_name.Name = "track_name";
            this.track_name.Size = new System.Drawing.Size(74, 16);
            this.track_name.TabIndex = 0;
            this.track_name.Text = "Say it Right";
            // 
            // track_artist
            // 
            this.track_artist.AutoSize = true;
            this.track_artist.Location = new System.Drawing.Point(34, 37);
            this.track_artist.Name = "track_artist";
            this.track_artist.Size = new System.Drawing.Size(87, 16);
            this.track_artist.TabIndex = 1;
            this.track_artist.Text = "Nelly Furtado";
            // 
            // track_duration
            // 
            this.track_duration.AutoSize = true;
            this.track_duration.Location = new System.Drawing.Point(164, 37);
            this.track_duration.Name = "track_duration";
            this.track_duration.Size = new System.Drawing.Size(31, 16);
            this.track_duration.TabIndex = 2;
            this.track_duration.Text = "3:54";
            // 
            // track_tag
            // 
            this.track_tag.AutoSize = true;
            this.track_tag.Location = new System.Drawing.Point(3, 10);
            this.track_tag.Name = "track_tag";
            this.track_tag.Size = new System.Drawing.Size(14, 16);
            this.track_tag.TabIndex = 3;
            this.track_tag.Text = "1";
            // 
            // Track
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.track_tag);
            this.Controls.Add(this.track_duration);
            this.Controls.Add(this.track_artist);
            this.Controls.Add(this.track_name);
            this.Name = "Track";
            this.Size = new System.Drawing.Size(209, 70);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Track_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Track_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Track_MouseUp);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label track_name;
        private System.Windows.Forms.Label track_artist;
        private System.Windows.Forms.Label track_duration;
        private System.Windows.Forms.Label track_tag;
    }
}
