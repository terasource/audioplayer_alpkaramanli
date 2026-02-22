namespace audioplayer_alpkaramanli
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
            this.components = new System.ComponentModel.Container();
            this.select_music = new System.Windows.Forms.Button();
            this.play_music = new System.Windows.Forms.Button();
            this.stop_music = new System.Windows.Forms.Button();
            this.pause_music = new System.Windows.Forms.Button();
            this.previous_music = new System.Windows.Forms.Button();
            this.next_music = new System.Windows.Forms.Button();
            this.shuffle_playlist = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.load_playlist = new System.Windows.Forms.Button();
            this.save_playlist = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.music_name_label = new System.Windows.Forms.ToolStripStatusLabel();
            this.music_duration_label = new System.Windows.Forms.ToolStripStatusLabel();
            this.timeToEnd_song_label = new System.Windows.Forms.ToolStripStatusLabel();
            this.timeToEnd_playlist_label = new System.Windows.Forms.ToolStripStatusLabel();
            this.music_year_label = new System.Windows.Forms.ToolStripStatusLabel();
            this.music_size_label = new System.Windows.Forms.ToolStripStatusLabel();
            this.music_title_label = new System.Windows.Forms.ToolStripStatusLabel();
            this.music_artist_label = new System.Windows.Forms.ToolStripStatusLabel();
            this.music_album_label = new System.Windows.Forms.ToolStripStatusLabel();
            this.music_genre_label = new System.Windows.Forms.ToolStripStatusLabel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.isLoopingTrack = new System.Windows.Forms.CheckBox();
            this.isLoopingPlaylist = new System.Windows.Forms.CheckBox();
            this.music_forward = new System.Windows.Forms.Button();
            this.music_rewind = new System.Windows.Forms.Button();
            this.playlist_label_form = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.selectFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.playlistToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.playToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.playToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.pauseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stopToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.previousToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.forwardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rewindToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.shuffleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loopTrackToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loopPlaylistToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.audioVisualizationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.waveformToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.samplesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.spectogramToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.playbackprogress = new System.Windows.Forms.ProgressBar();
            this.volume_bar = new System.Windows.Forms.TrackBar();
            this.volume_label = new System.Windows.Forms.Label();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.volume_bar)).BeginInit();
            this.SuspendLayout();
            // 
            // select_music
            // 
            this.select_music.Location = new System.Drawing.Point(743, 31);
            this.select_music.Name = "select_music";
            this.select_music.Size = new System.Drawing.Size(91, 23);
            this.select_music.TabIndex = 0;
            this.select_music.Text = "Select File";
            this.select_music.UseVisualStyleBackColor = true;
            this.select_music.Click += new System.EventHandler(this.select_music_Click);
            // 
            // play_music
            // 
            this.play_music.Location = new System.Drawing.Point(215, 373);
            this.play_music.Name = "play_music";
            this.play_music.Size = new System.Drawing.Size(75, 23);
            this.play_music.TabIndex = 2;
            this.play_music.Text = "Play";
            this.play_music.UseVisualStyleBackColor = true;
            this.play_music.Click += new System.EventHandler(this.play_music_Click);
            // 
            // stop_music
            // 
            this.stop_music.Location = new System.Drawing.Point(134, 431);
            this.stop_music.Name = "stop_music";
            this.stop_music.Size = new System.Drawing.Size(75, 23);
            this.stop_music.TabIndex = 3;
            this.stop_music.Text = "Stop";
            this.stop_music.UseVisualStyleBackColor = true;
            this.stop_music.Click += new System.EventHandler(this.stop_music_Click);
            // 
            // pause_music
            // 
            this.pause_music.Location = new System.Drawing.Point(215, 402);
            this.pause_music.Name = "pause_music";
            this.pause_music.Size = new System.Drawing.Size(75, 23);
            this.pause_music.TabIndex = 6;
            this.pause_music.Text = "Pause";
            this.pause_music.UseVisualStyleBackColor = true;
            this.pause_music.Click += new System.EventHandler(this.pause_music_Click);
            // 
            // previous_music
            // 
            this.previous_music.Location = new System.Drawing.Point(134, 373);
            this.previous_music.Name = "previous_music";
            this.previous_music.Size = new System.Drawing.Size(75, 23);
            this.previous_music.TabIndex = 7;
            this.previous_music.Text = "Previous";
            this.previous_music.UseVisualStyleBackColor = true;
            this.previous_music.Click += new System.EventHandler(this.previous_music_Click);
            // 
            // next_music
            // 
            this.next_music.Location = new System.Drawing.Point(296, 373);
            this.next_music.Name = "next_music";
            this.next_music.Size = new System.Drawing.Size(75, 23);
            this.next_music.TabIndex = 8;
            this.next_music.Text = "Next";
            this.next_music.UseVisualStyleBackColor = true;
            this.next_music.Click += new System.EventHandler(this.next_music_Click);
            // 
            // shuffle_playlist
            // 
            this.shuffle_playlist.Location = new System.Drawing.Point(296, 431);
            this.shuffle_playlist.Name = "shuffle_playlist";
            this.shuffle_playlist.Size = new System.Drawing.Size(75, 23);
            this.shuffle_playlist.TabIndex = 11;
            this.shuffle_playlist.Text = "Shuffle";
            this.shuffle_playlist.UseVisualStyleBackColor = true;
            this.shuffle_playlist.Click += new System.EventHandler(this.shuffle_playlist_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(593, 58);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(241, 359);
            this.flowLayoutPanel1.TabIndex = 12;
            // 
            // load_playlist
            // 
            this.load_playlist.Location = new System.Drawing.Point(679, 422);
            this.load_playlist.Name = "load_playlist";
            this.load_playlist.Size = new System.Drawing.Size(75, 23);
            this.load_playlist.TabIndex = 13;
            this.load_playlist.Text = "Load";
            this.load_playlist.UseVisualStyleBackColor = true;
            this.load_playlist.Click += new System.EventHandler(this.load_playlist_Click);
            // 
            // save_playlist
            // 
            this.save_playlist.Location = new System.Drawing.Point(759, 422);
            this.save_playlist.Name = "save_playlist";
            this.save_playlist.Size = new System.Drawing.Size(75, 23);
            this.save_playlist.TabIndex = 14;
            this.save_playlist.Text = "Save";
            this.save_playlist.UseVisualStyleBackColor = true;
            this.save_playlist.Click += new System.EventHandler(this.save_playlist_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.music_name_label,
            this.music_duration_label,
            this.timeToEnd_song_label,
            this.timeToEnd_playlist_label,
            this.music_year_label,
            this.music_size_label,
            this.music_title_label,
            this.music_artist_label,
            this.music_album_label,
            this.music_genre_label});
            this.statusStrip1.Location = new System.Drawing.Point(0, 505);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.ShowItemToolTips = true;
            this.statusStrip1.Size = new System.Drawing.Size(878, 26);
            this.statusStrip1.TabIndex = 21;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // music_name_label
            // 
            this.music_name_label.Name = "music_name_label";
            this.music_name_label.Size = new System.Drawing.Size(49, 20);
            this.music_name_label.Text = "Name";
            // 
            // music_duration_label
            // 
            this.music_duration_label.Name = "music_duration_label";
            this.music_duration_label.Size = new System.Drawing.Size(67, 20);
            this.music_duration_label.Text = "Duration";
            // 
            // timeToEnd_song_label
            // 
            this.timeToEnd_song_label.Name = "timeToEnd_song_label";
            this.timeToEnd_song_label.Size = new System.Drawing.Size(83, 20);
            this.timeToEnd_song_label.Text = "TimeToEnd";
            // 
            // timeToEnd_playlist_label
            // 
            this.timeToEnd_playlist_label.Name = "timeToEnd_playlist_label";
            this.timeToEnd_playlist_label.Size = new System.Drawing.Size(129, 20);
            this.timeToEnd_playlist_label.Text = "TimeToEndPlaylist";
            // 
            // music_year_label
            // 
            this.music_year_label.Name = "music_year_label";
            this.music_year_label.Size = new System.Drawing.Size(37, 20);
            this.music_year_label.Text = "Year";
            // 
            // music_size_label
            // 
            this.music_size_label.Name = "music_size_label";
            this.music_size_label.Size = new System.Drawing.Size(36, 20);
            this.music_size_label.Text = "Size";
            // 
            // music_title_label
            // 
            this.music_title_label.Name = "music_title_label";
            this.music_title_label.Size = new System.Drawing.Size(38, 20);
            this.music_title_label.Text = "Title";
            // 
            // music_artist_label
            // 
            this.music_artist_label.Name = "music_artist_label";
            this.music_artist_label.Size = new System.Drawing.Size(44, 20);
            this.music_artist_label.Text = "Artist";
            // 
            // music_album_label
            // 
            this.music_album_label.Name = "music_album_label";
            this.music_album_label.Size = new System.Drawing.Size(53, 20);
            this.music_album_label.Text = "Album";
            // 
            // music_genre_label
            // 
            this.music_genre_label.Name = "music_genre_label";
            this.music_genre_label.Size = new System.Drawing.Size(48, 20);
            this.music_genre_label.Text = "Genre";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // isLoopingTrack
            // 
            this.isLoopingTrack.AutoSize = true;
            this.isLoopingTrack.Location = new System.Drawing.Point(12, 396);
            this.isLoopingTrack.Name = "isLoopingTrack";
            this.isLoopingTrack.Size = new System.Drawing.Size(98, 20);
            this.isLoopingTrack.TabIndex = 22;
            this.isLoopingTrack.Text = "Loop Track";
            this.isLoopingTrack.UseVisualStyleBackColor = true;
            this.isLoopingTrack.CheckStateChanged += new System.EventHandler(this.isLoopingTrack_CheckStateChanged);
            // 
            // isLoopingPlaylist
            // 
            this.isLoopingPlaylist.AutoSize = true;
            this.isLoopingPlaylist.Location = new System.Drawing.Point(12, 422);
            this.isLoopingPlaylist.Name = "isLoopingPlaylist";
            this.isLoopingPlaylist.Size = new System.Drawing.Size(106, 20);
            this.isLoopingPlaylist.TabIndex = 23;
            this.isLoopingPlaylist.Text = "Loop Playlist";
            this.isLoopingPlaylist.UseVisualStyleBackColor = true;
            this.isLoopingPlaylist.CheckStateChanged += new System.EventHandler(this.isLoopingPlaylist_CheckStateChanged);
            // 
            // music_forward
            // 
            this.music_forward.Location = new System.Drawing.Point(296, 402);
            this.music_forward.Name = "music_forward";
            this.music_forward.Size = new System.Drawing.Size(75, 23);
            this.music_forward.TabIndex = 26;
            this.music_forward.Text = "Forward";
            this.music_forward.UseVisualStyleBackColor = true;
            this.music_forward.Click += new System.EventHandler(this.music_forward_Click);
            // 
            // music_rewind
            // 
            this.music_rewind.Location = new System.Drawing.Point(134, 402);
            this.music_rewind.Name = "music_rewind";
            this.music_rewind.Size = new System.Drawing.Size(75, 23);
            this.music_rewind.TabIndex = 27;
            this.music_rewind.Text = "Rewind";
            this.music_rewind.UseVisualStyleBackColor = true;
            this.music_rewind.Click += new System.EventHandler(this.music_rewind_Click);
            // 
            // playlist_label_form
            // 
            this.playlist_label_form.AutoSize = true;
            this.playlist_label_form.Location = new System.Drawing.Point(620, 425);
            this.playlist_label_form.Name = "playlist_label_form";
            this.playlist_label_form.Size = new System.Drawing.Size(53, 16);
            this.playlist_label_form.TabIndex = 28;
            this.playlist_label_form.Text = "Playlist:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(76, 49);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(354, 274);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 29;
            this.pictureBox1.TabStop = false;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.playToolStripMenuItem,
            this.optionsToolStripMenuItem,
            this.audioVisualizationToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(878, 28);
            this.menuStrip1.TabIndex = 30;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.selectFileToolStripMenuItem,
            this.playlistToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // selectFileToolStripMenuItem
            // 
            this.selectFileToolStripMenuItem.Name = "selectFileToolStripMenuItem";
            this.selectFileToolStripMenuItem.Size = new System.Drawing.Size(159, 26);
            this.selectFileToolStripMenuItem.Text = "Select File";
            this.selectFileToolStripMenuItem.Click += new System.EventHandler(this.selectFileToolStripMenuItem_Click);
            // 
            // playlistToolStripMenuItem
            // 
            this.playlistToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loadToolStripMenuItem,
            this.saveToolStripMenuItem});
            this.playlistToolStripMenuItem.Name = "playlistToolStripMenuItem";
            this.playlistToolStripMenuItem.Size = new System.Drawing.Size(159, 26);
            this.playlistToolStripMenuItem.Text = "Playlist";
            // 
            // loadToolStripMenuItem
            // 
            this.loadToolStripMenuItem.Name = "loadToolStripMenuItem";
            this.loadToolStripMenuItem.Size = new System.Drawing.Size(125, 26);
            this.loadToolStripMenuItem.Text = "Load";
            this.loadToolStripMenuItem.Click += new System.EventHandler(this.loadToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(125, 26);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // playToolStripMenuItem
            // 
            this.playToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.playToolStripMenuItem1,
            this.pauseToolStripMenuItem,
            this.stopToolStripMenuItem,
            this.nextToolStripMenuItem,
            this.previousToolStripMenuItem,
            this.forwardToolStripMenuItem,
            this.rewindToolStripMenuItem});
            this.playToolStripMenuItem.Name = "playToolStripMenuItem";
            this.playToolStripMenuItem.Size = new System.Drawing.Size(81, 24);
            this.playToolStripMenuItem.Text = "Playback";
            // 
            // playToolStripMenuItem1
            // 
            this.playToolStripMenuItem1.Name = "playToolStripMenuItem1";
            this.playToolStripMenuItem1.Size = new System.Drawing.Size(174, 26);
            this.playToolStripMenuItem1.Text = "Play";
            this.playToolStripMenuItem1.Click += new System.EventHandler(this.playToolStripMenuItem1_Click);
            // 
            // pauseToolStripMenuItem
            // 
            this.pauseToolStripMenuItem.Name = "pauseToolStripMenuItem";
            this.pauseToolStripMenuItem.Size = new System.Drawing.Size(174, 26);
            this.pauseToolStripMenuItem.Text = "Pause";
            this.pauseToolStripMenuItem.Click += new System.EventHandler(this.pauseToolStripMenuItem_Click);
            // 
            // stopToolStripMenuItem
            // 
            this.stopToolStripMenuItem.Name = "stopToolStripMenuItem";
            this.stopToolStripMenuItem.Size = new System.Drawing.Size(174, 26);
            this.stopToolStripMenuItem.Text = "Stop";
            this.stopToolStripMenuItem.Click += new System.EventHandler(this.stopToolStripMenuItem_Click);
            // 
            // nextToolStripMenuItem
            // 
            this.nextToolStripMenuItem.Name = "nextToolStripMenuItem";
            this.nextToolStripMenuItem.Size = new System.Drawing.Size(174, 26);
            this.nextToolStripMenuItem.Text = "Next";
            this.nextToolStripMenuItem.Click += new System.EventHandler(this.nextToolStripMenuItem_Click);
            // 
            // previousToolStripMenuItem
            // 
            this.previousToolStripMenuItem.Name = "previousToolStripMenuItem";
            this.previousToolStripMenuItem.Size = new System.Drawing.Size(174, 26);
            this.previousToolStripMenuItem.Text = "Previous";
            this.previousToolStripMenuItem.Click += new System.EventHandler(this.previousToolStripMenuItem_Click);
            // 
            // forwardToolStripMenuItem
            // 
            this.forwardToolStripMenuItem.Name = "forwardToolStripMenuItem";
            this.forwardToolStripMenuItem.Size = new System.Drawing.Size(174, 26);
            this.forwardToolStripMenuItem.Text = "Forward (5s)";
            this.forwardToolStripMenuItem.Click += new System.EventHandler(this.forwardToolStripMenuItem_Click);
            // 
            // rewindToolStripMenuItem
            // 
            this.rewindToolStripMenuItem.Name = "rewindToolStripMenuItem";
            this.rewindToolStripMenuItem.Size = new System.Drawing.Size(174, 26);
            this.rewindToolStripMenuItem.Text = "Rewind (5s)";
            this.rewindToolStripMenuItem.Click += new System.EventHandler(this.rewindToolStripMenuItem_Click);
            // 
            // optionsToolStripMenuItem
            // 
            this.optionsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.shuffleToolStripMenuItem,
            this.loopTrackToolStripMenuItem,
            this.loopPlaylistToolStripMenuItem});
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            this.optionsToolStripMenuItem.Size = new System.Drawing.Size(75, 24);
            this.optionsToolStripMenuItem.Text = "Options";
            // 
            // shuffleToolStripMenuItem
            // 
            this.shuffleToolStripMenuItem.Name = "shuffleToolStripMenuItem";
            this.shuffleToolStripMenuItem.Size = new System.Drawing.Size(176, 26);
            this.shuffleToolStripMenuItem.Text = "Shuffle";
            this.shuffleToolStripMenuItem.Click += new System.EventHandler(this.shuffleToolStripMenuItem_Click);
            // 
            // loopTrackToolStripMenuItem
            // 
            this.loopTrackToolStripMenuItem.CheckOnClick = true;
            this.loopTrackToolStripMenuItem.Name = "loopTrackToolStripMenuItem";
            this.loopTrackToolStripMenuItem.Size = new System.Drawing.Size(176, 26);
            this.loopTrackToolStripMenuItem.Text = "Loop Track";
            this.loopTrackToolStripMenuItem.Click += new System.EventHandler(this.loopTrackToolStripMenuItem_Click);
            // 
            // loopPlaylistToolStripMenuItem
            // 
            this.loopPlaylistToolStripMenuItem.CheckOnClick = true;
            this.loopPlaylistToolStripMenuItem.Name = "loopPlaylistToolStripMenuItem";
            this.loopPlaylistToolStripMenuItem.Size = new System.Drawing.Size(176, 26);
            this.loopPlaylistToolStripMenuItem.Text = "Loop Playlist";
            this.loopPlaylistToolStripMenuItem.Click += new System.EventHandler(this.loopPlaylistToolStripMenuItem_Click);
            // 
            // audioVisualizationToolStripMenuItem
            // 
            this.audioVisualizationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.waveformToolStripMenuItem,
            this.samplesToolStripMenuItem,
            this.spectogramToolStripMenuItem});
            this.audioVisualizationToolStripMenuItem.Name = "audioVisualizationToolStripMenuItem";
            this.audioVisualizationToolStripMenuItem.Size = new System.Drawing.Size(151, 24);
            this.audioVisualizationToolStripMenuItem.Text = "Audio Visualization";
            // 
            // waveformToolStripMenuItem
            // 
            this.waveformToolStripMenuItem.Name = "waveformToolStripMenuItem";
            this.waveformToolStripMenuItem.Size = new System.Drawing.Size(178, 26);
            this.waveformToolStripMenuItem.Text = "Waveform";
            this.waveformToolStripMenuItem.Click += new System.EventHandler(this.waveformToolStripMenuItem_Click);
            // 
            // samplesToolStripMenuItem
            // 
            this.samplesToolStripMenuItem.Name = "samplesToolStripMenuItem";
            this.samplesToolStripMenuItem.Size = new System.Drawing.Size(178, 26);
            this.samplesToolStripMenuItem.Text = "Samples";
            this.samplesToolStripMenuItem.Click += new System.EventHandler(this.samplesToolStripMenuItem_Click);
            // 
            // spectogramToolStripMenuItem
            // 
            this.spectogramToolStripMenuItem.Name = "spectogramToolStripMenuItem";
            this.spectogramToolStripMenuItem.Size = new System.Drawing.Size(178, 26);
            this.spectogramToolStripMenuItem.Text = "Spectrogram";
            this.spectogramToolStripMenuItem.Click += new System.EventHandler(this.spectogramToolStripMenuItem_Click);
            // 
            // playbackprogress
            // 
            this.playbackprogress.Location = new System.Drawing.Point(76, 329);
            this.playbackprogress.Name = "playbackprogress";
            this.playbackprogress.Size = new System.Drawing.Size(354, 23);
            this.playbackprogress.TabIndex = 31;
            // 
            // volume_bar
            // 
            this.volume_bar.Location = new System.Drawing.Point(389, 373);
            this.volume_bar.Maximum = 100;
            this.volume_bar.Name = "volume_bar";
            this.volume_bar.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.volume_bar.Size = new System.Drawing.Size(56, 104);
            this.volume_bar.TabIndex = 32;
            this.volume_bar.Value = 50;
            this.volume_bar.Scroll += new System.EventHandler(this.volumeBar_Scroll);
            // 
            // volume_label
            // 
            this.volume_label.AutoSize = true;
            this.volume_label.Location = new System.Drawing.Point(377, 480);
            this.volume_label.Name = "volume_label";
            this.volume_label.Size = new System.Drawing.Size(53, 16);
            this.volume_label.TabIndex = 33;
            this.volume_label.Text = "Volume";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(878, 531);
            this.Controls.Add(this.volume_label);
            this.Controls.Add(this.volume_bar);
            this.Controls.Add(this.playbackprogress);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.playlist_label_form);
            this.Controls.Add(this.music_rewind);
            this.Controls.Add(this.music_forward);
            this.Controls.Add(this.isLoopingPlaylist);
            this.Controls.Add(this.isLoopingTrack);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.save_playlist);
            this.Controls.Add(this.load_playlist);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.shuffle_playlist);
            this.Controls.Add(this.next_music);
            this.Controls.Add(this.previous_music);
            this.Controls.Add(this.pause_music);
            this.Controls.Add(this.stop_music);
            this.Controls.Add(this.play_music);
            this.Controls.Add(this.select_music);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.volume_bar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button select_music;
        private System.Windows.Forms.Button play_music;
        private System.Windows.Forms.Button stop_music;
        private System.Windows.Forms.Button pause_music;
        private System.Windows.Forms.Button previous_music;
        private System.Windows.Forms.Button next_music;
        private System.Windows.Forms.Button shuffle_playlist;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button load_playlist;
        private System.Windows.Forms.Button save_playlist;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel music_name_label;
        private System.Windows.Forms.ToolStripStatusLabel music_duration_label;
        private System.Windows.Forms.ToolStripStatusLabel music_size_label;
        private System.Windows.Forms.ToolStripStatusLabel music_artist_label;
        private System.Windows.Forms.ToolStripStatusLabel music_title_label;
        private System.Windows.Forms.ToolStripStatusLabel music_album_label;
        private System.Windows.Forms.ToolStripStatusLabel music_year_label;
        private System.Windows.Forms.ToolStripStatusLabel music_genre_label;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.CheckBox isLoopingTrack;
        private System.Windows.Forms.CheckBox isLoopingPlaylist;
        private System.Windows.Forms.Button music_forward;
        private System.Windows.Forms.Button music_rewind;
        private System.Windows.Forms.ToolStripStatusLabel timeToEnd_song_label;
        private System.Windows.Forms.ToolStripStatusLabel timeToEnd_playlist_label;
        private System.Windows.Forms.Label playlist_label_form;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem playToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem playToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem pauseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stopToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nextToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem previousToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem forwardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rewindToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem shuffleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loopTrackToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loopPlaylistToolStripMenuItem;
        private System.Windows.Forms.ProgressBar playbackprogress;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem selectFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem playlistToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.TrackBar volume_bar;
        private System.Windows.Forms.Label volume_label;
        private System.Windows.Forms.ToolStripMenuItem audioVisualizationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem waveformToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem samplesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem spectogramToolStripMenuItem;
    }
}

