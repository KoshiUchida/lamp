using System.DirectoryServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace lamp
{
    public partial class LampForm : Form
    {
        // タイマー
        int m_Timer;

        // タイマーの保存
        int m_SaveTimer;

        // クールタイム
        int m_CoolTime;

        // クールタイムの保存
        int m_SaveCoolTime;

        // クールタイムを動かすか？
        bool m_MoveCoolTime = false;

        // タイマーを止めるか
        bool m_StopTimer = false;

        // タイマーがセットされたか
        bool m_SetTimer = false;

        // 表示フレームの番号
        int frameIndex = 0;

        // フレームマス
        int frameX = 3;
        int frameY = 2;

        // フレームのピクセル数
        int FrameWidth => Resource1.Tex_Fire.Width / frameX;
        int FrameHeight => Resource1.Tex_Fire.Height / frameY;

        private Bitmap _fire;  // 使い回す実体（起動時に1回だけ作る）

        private Bitmap[] _animationFrames; // 各アニメーションフレームを保持する配列


        // BGM再生用オブジェクト
        private readonly NAudio.Wave.WaveOutEvent waveOutEvent;
        private readonly NAudio.Wave.WaveOutEvent waveOutEvent2;
        private readonly NAudio.Wave.Mp3FileReader BGM_Main;
        private readonly NAudio.Wave.Mp3FileReader BGM_Sub;

        // BGMを再生するか
        bool m_PlayBGM = true;

        public LampForm()
        {
            InitializeComponent();

            _fire = (Bitmap)Resource1.Tex_Fire.Clone();
            _fire.MakeTransparent(_fire.GetPixel(0, 0)); // 透明化は一度だけ実行

            // アニメーションフレームを事前に生成
            int totalFrames = frameX * frameY;
            _animationFrames = new Bitmap[totalFrames];

            for (int i = 0; i < totalFrames; i++)
            {
                int fx = i % frameX;
                int fy = i / frameX;
                Rectangle srcRect = new Rectangle(fx * FrameWidth, fy * FrameHeight, FrameWidth, FrameHeight);

                // 各フレームのBitmapを作成し、そこに_fireから該当部分を描画
                _animationFrames[i] = new Bitmap(FrameWidth, FrameHeight, _fire.PixelFormat);
                using (Graphics g = Graphics.FromImage(_animationFrames[i]))
                {
                    // ここで一度だけ切り出し描画を行う
                    // このDrawImageは Paint イベントほど頻繁ではないため、リークのリスクが低いことを期待
                    g.DrawImage(_fire, new Rectangle(0, 0, FrameWidth, FrameHeight),
                                srcRect, GraphicsUnit.Pixel);
                }
            }

            // BGMファイルのロード
            var buffer = Resource1.BGM_Main;
            BGM_Main = new NAudio.Wave.Mp3FileReader(buffer);
            buffer = Resource1.BGM_Sub;
            BGM_Sub = new NAudio.Wave.Mp3FileReader(buffer);

            // BGM再生用オブジェクトの生成と初期化
            waveOutEvent = new NAudio.Wave.WaveOutEvent();
            waveOutEvent.Init(BGM_Main);
            waveOutEvent.PlaybackStopped += (sender, e) =>
            {
                BGM_Main.Seek(0, SeekOrigin.Begin);
                waveOutEvent.Play();
            };
            waveOutEvent2 = new NAudio.Wave.WaveOutEvent();
            waveOutEvent2.Init(BGM_Sub);
            waveOutEvent2.PlaybackStopped += (sender, e) =>
            {
                BGM_Sub.Seek(0, SeekOrigin.Begin);
                waveOutEvent2.Play();
            };
        }



        private void LampForm_Load(object sender, EventArgs e)
        {
            m_Timer = 0;
            m_SaveTimer = 0;
            m_CoolTime = 0;
            m_SaveCoolTime = 0;
            m_StopTimer = false;
            m_SetTimer = false;

            PB_Fire.Parent = PB_Lamp;

            L_Hour.Parent = PB_Lamp;
            L_Minute.Parent = PB_Lamp;
            L_Second.Parent = PB_Lamp;
            L_CoolTimeM.Parent = PB_Lamp;
            L_CoolTimeS.Parent = PB_Lamp;

            _fire.MakeTransparent(_fire.GetPixel(0, 0));


            T_FireDrawTick.Start();

            // サブBGMの再生
            waveOutEvent2.Play();
        }

        // タイマーの表示を更新する
        private void DrawTimer(int time)
        {
            // 時間を取得する変数
            int time_h;
            int time_m;
            int time_s;

            // 残り時間から時間を計算
            time_h = time / 3600;
            time_m = time % 3600 / 60;
            time_s = time % 3600 % 60;

            // タイマーの表示を更新する
            TB_TimerH.Text = time_h.ToString();
            TB_TimerM.Text = time_m.ToString();
            TB_TimerS.Text = time_s.ToString();
        }

        // クールタイムの表示を更新する
        private void DrawCoolTime(int time)
        {
            // 時間を取得する変数
            int time_m;
            int time_s;

            // 残り時間から時間を計算
            time_m = time % 3600 / 60;
            time_s = time % 3600 % 60;

            // タイマーの表示を更新する
            TB_CoolTimeM.Text = time_m.ToString();
            TB_CoolTimeS.Text = time_s.ToString();
        }

        // タイマーを読み取り専用にするか
        private void TimerIsReadOnly(bool yes)
        {
            TB_TimerH.Enabled = !yes;
            TB_TimerM.Enabled = !yes;
            TB_TimerS.Enabled = !yes;
            TB_CoolTimeM.Enabled = !yes;
            TB_CoolTimeS.Enabled = !yes;
        }

        // タイマーを止める
        private void StopTimer()
        {
            T_Timer.Stop();
            m_StopTimer = true;

            // B_TimerStopAndResumeのテキストを「リジューム」に変更
            B_TimerStopAndResume.Text = "リジューム";

            // メインBGMの停止
            waveOutEvent.Pause();
        }

        // タイマー再開
        private void ResumeTimer()
        {
            // タイマーを再開
            T_Timer.Start();
            m_StopTimer = false;

            // ボタンのテキストを「ストップ」に変更
            B_TimerStopAndResume.Text = "ストップ";

            // メインBGMの再生
            if(m_PlayBGM)
                waveOutEvent.Play();
        }

        // _TimerStopAndResumeを押せないようにする
        private void TimerStopAndResumeNotEnabled()
        {
            B_TimerStopAndResume.Enabled = false;

            // B_TimerStopAndResumeのテキストを「ストップ」に変更
            B_TimerStopAndResume.Text = "ストップ";
        }

        private void T_Timer_Tick(object sender, EventArgs e)
        {
            if (m_StopTimer) return;

            // もし、m_MoveCoolTimeがtrueのとき
            if (m_MoveCoolTime)
            {
                m_CoolTime -= 1;

                if (m_CoolTime == 0)
                {
                    m_Timer = m_SaveTimer;
                    m_CoolTime = m_SaveCoolTime;
                    m_MoveCoolTime = false;


                    // 終了のお知らせSE
                    PlaySE_EndTimer();


                    // メインBGMの再生
                    waveOutEvent.Play();

                    // 火を付けるSE
                    PlaySE_FireStart();
                }

                DrawCoolTime(m_CoolTime);

                return;
            }

            // 時間を経過させる
            m_Timer -= 1;
            // もし、時間が超過したら
            if (m_Timer == 0)
            {
                m_CoolTime = m_SaveCoolTime;

                if (m_CoolTime == 0)
                {
                    // タイマーを止める
                    StopTimer();

                    // タイマーがセットされていないとフラグを立てる
                    m_SetTimer = false;

                    // B_TimerStopAndResumeを押せないようにする
                    TimerStopAndResumeNotEnabled();

                    // タイマーを読み取り専用じゃないようにする
                    TimerIsReadOnly(false);

                    // B_TimerStartAndResetのテキストを「スタート」に変更
                    B_TimerStartAndReset.Text = "スタート";
                }
                else
                {
                    m_MoveCoolTime = true;

                    // メインBGMの停止
                    waveOutEvent.Pause();

                    // 火を消すSE
                    PlaySE_FireEnd();
                }

                // 終了のお知らせSE
                PlaySE_EndTimer();
            }

            // 残り時間の表示を更新する
            DrawTimer(m_Timer);
        }

        // タイマーリセット
        private void TimerReset()
        {
            // タイマーを止める
            StopTimer();
            m_SetTimer = false;

            // タイマーを初期化
            m_Timer = 0;
            m_CoolTime = 0;

            // 残り時間の表示を更新する
            DrawTimer(0);
            DrawCoolTime(0);

            // B_TimerStartAndResetのテキストを「スタート」に変更
            B_TimerStartAndReset.Text = "スタート";

            // B_TimerStartAndResetを押せるにする
            B_TimerStartAndReset.Enabled = true;

            // タイマーを読み取り専用じゃないようにする
            TimerIsReadOnly(false);

            // B_TimerStopAndResumeを押せないようにする
            TimerStopAndResumeNotEnabled();

            // クールタイムを止める
            m_MoveCoolTime = false;

            // 火を消すSE
            PlaySE_FireEnd();

            // メインBGMの停止
            waveOutEvent.Pause();
        }

        private void StartTimer()
        {
            // 時間を取得する変数
            int time_h;
            int time_m;
            int time_s;

            // 時間を正常に読み取れた場合
            if (int.TryParse(TB_TimerH.Text, out time_h) &&
                int.TryParse(TB_TimerM.Text, out time_m) &&
                int.TryParse(TB_TimerS.Text, out time_s))
            {
                // 時間を計算し、タイマーに入れる
                m_Timer = time_h * 3600 + time_m * 60 + time_s;

                // もし、0の場合も読み取れていないとして早期リターン
                if (m_Timer == 0) return;

                // タイマーを動かす
                T_Timer.Start();
                m_StopTimer = false;

                // B_TimerStopAndResumeを押せるようにする
                B_TimerStopAndResume.Enabled = true;

                // タイマーがセットされたフラグを立てる
                m_SetTimer = true;

                // タイマーを読み取り専用にする
                TimerIsReadOnly(true);

                // B_TimerStartAndResetのテキストを「リセット」に変更
                B_TimerStartAndReset.Text = "リセット";

                // メインBGMの再生
                if (m_PlayBGM)
                    waveOutEvent.Play();

                // もし、クールタイムを正常に読み取れたら
                if (
                int.TryParse(TB_CoolTimeM.Text, out time_m) &&
                int.TryParse(TB_CoolTimeS.Text, out time_s))
                {
                    // 時間を計算し、タイマーに入れる
                    m_CoolTime = time_m * 60 + time_s;

                    // 時間を保存
                    m_SaveCoolTime = m_CoolTime;
                    m_SaveTimer = m_Timer;
                }
            }


            // 火を付けるSE
            PlaySE_FireStart();
        }

        private void B_TimerStart_Click(object sender, EventArgs e)
        {
            // タイマーがセットされていたら
            // リセットする
            if (m_SetTimer)
            {
                TimerReset();

                // 早期リターン
                return;
            }

            // タイマーがセットされていなかったら
            // スタートする
            StartTimer();
        }

        private void B_TimerStopAndResume_Click(object sender, EventArgs e)
        {
            //タイマーがセットされていないときの早期リターン
            if (!m_SetTimer) return;



            // タイマーが進んでいたら
            if (!m_StopTimer)
            {
                // タイマーを止める
                StopTimer();

                // 火を消すSE
                PlaySE_FireEnd();
            }
            // タイマーが止まってたら
            else
            {
                // タイマー再開
                ResumeTimer();

                // 火を付けるSE
                PlaySE_FireStart();
            }
        }

        private void T_FireDrawTick_Tick(object sender, EventArgs e)
        {
            frameIndex++;
            if (frameIndex >= frameX * frameY) frameIndex = 0;

            PB_Fire.Invalidate();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            // タイマーが停止している（初期状態またはリセット後）場合
            // 火を非表示にする（完全に透明な色で塗りつぶす）
            if (!m_SetTimer || m_StopTimer)
            {
                e.Graphics.FillRectangle(Brushes.Transparent, PB_Fire.ClientRectangle);
                return;
            }

            // 通常のアニメーション描画
            if (_animationFrames == null || _animationFrames.Length == 0) return;

            Bitmap currentFrame = _animationFrames[frameIndex];
            if (currentFrame == null) return;

            Rectangle dst = PB_Fire.ClientRectangle;

            // 事前生成されたフレームをそのまま描画
            // このDrawImageは SourceRectangle を使わないシンプルな転送になる
            e.Graphics.DrawImage(currentFrame, dst);
        }

        private void LampForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _fire?.Dispose();
            if (_animationFrames != null)
            {
                foreach (var frame in _animationFrames)
                {
                    frame?.Dispose();
                }
            }
        }


        // 終了のお知らせSE
        private void PlaySE_EndTimer()
        {
            Task.Run(() =>
            {
                byte[] buffer;
                using var original = Resource1.SE_EndTimer;
                using var ms = new MemoryStream();
                original.Position = 0;
                original.CopyTo(ms);
                buffer = ms.ToArray();

                // 再生処理
                using var stream = new MemoryStream(buffer);
                using var reader = new NAudio.Wave.Mp3FileReader(stream);
                using var output = new NAudio.Wave.WaveOutEvent();
                output.Init(reader);
                output.Play();

                // 再生終了まで待機
                while (output.PlaybackState == NAudio.Wave.PlaybackState.Playing)
                {
                    Task.Delay(10).Wait();
                }
            });
        }

        // 火を付けるSE
        private void PlaySE_FireStart()
        {
            Task.Run(() =>
            {
                byte[] buffer;
                using var original = Resource1.SE_FireStart;
                using var ms = new MemoryStream();
                original.Position = 0;
                original.CopyTo(ms);
                buffer = ms.ToArray();

                // 再生処理
                using var stream = new MemoryStream(buffer);
                using var reader = new NAudio.Wave.Mp3FileReader(stream);
                using var output = new NAudio.Wave.WaveOutEvent();
                output.Init(reader);
                output.Play();

                // 再生終了まで待機
                while (output.PlaybackState == NAudio.Wave.PlaybackState.Playing)
                {
                    Task.Delay(10).Wait();
                }
            });
        }

        // 火を消すSE
        private void PlaySE_FireEnd()
        {

            Task.Run(() =>
            {
                byte[] buffer;
                using var original = Resource1.SE_FireEnd;
                using var ms = new MemoryStream();
                original.Position = 0;
                original.CopyTo(ms);
                buffer = ms.ToArray();

                // 再生処理
                using var stream = new MemoryStream(buffer);
                using var reader = new NAudio.Wave.Mp3FileReader(stream);
                using var output = new NAudio.Wave.WaveOutEvent();
                output.Init(reader);
                output.Play();

                // 再生終了まで待機
                while (output.PlaybackState == NAudio.Wave.PlaybackState.Playing)
                {
                    Task.Delay(10).Wait();
                }
            });
        }

        private void PB_SoundOnOff_Click(object sender, EventArgs e)
        {
            if (m_PlayBGM)
            {
                m_PlayBGM = false;

                PB_SoundOnOff.Image = Resource1.Tex_SoundOffV2;

                waveOutEvent2.Pause();

                if (!m_StopTimer)
                    waveOutEvent.Pause();
            }
            else
            {
                m_PlayBGM = true;
                PB_SoundOnOff.Image = Resource1.Tex_SoundOnV2;

                waveOutEvent2.Play();

                if (m_StopTimer)
                    waveOutEvent.Play();
            }
        }
    }
}
