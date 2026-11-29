using System.Globalization;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Text;
using YMH219_SpeechApp.Services;

namespace YMH219_SpeechApp.Forms;

public class MainForm : Form
{
    private readonly TextToSpeechService _ttsService = new();
    private readonly SpeechToTextService _sttService = new();
    private IReadOnlyList<RecognizerInfo> _recognizers = Array.Empty<RecognizerInfo>();

    private Label _lblActiveStatus = null!;

    // TTS Controls
    private RichTextBox _rtbTtsInput = null!;
    private ComboBox _cmbVoices = null!;
    private TrackBar _trkRate = null!;
    private TrackBar _trkVolume = null!;
    private Label _lblRateVal = null!;
    private Label _lblVolVal = null!;
    private Button _btnSpeak = null!;
    private Button _btnPauseResume = null!;
    private Button _btnStopSpeak = null!;
    private Button _btnClearTts = null!;

    // STT Controls
    private ComboBox _cmbRecognizers = null!;
    private Button _btnStartListen = null!;
    private Button _btnStopListen = null!;
    private Button _btnClearStt = null!;
    private Button _btnSaveStt = null!;
    private Button _btnSendToTts = null!;
    private Label _lblHypothesis = null!;
    private RichTextBox _rtbSttTranscript = null!;
    private ListBox _lstRecognitionHistory = null!;

    public MainForm()
    {
        Text = "YMH 219 - Speech-to-Text & Text-to-Speech Uygulaması";
        ClientSize = new Size(920, 680);
        MinimumSize = new Size(860, 620);
        StartPosition = FormStartPosition.CenterScreen;

        InitializeUi();
        BindServices();
        LoadSpeechResources();
    }

    private void InitializeUi()
    {
        _lblActiveStatus = new Label
        {
            Dock = DockStyle.Top,
            Height = 38,
            BackColor = Color.FromArgb(30, 41, 59),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(14, 0, 0, 0),
            Text = "Aktif İşlem: Hazır"
        };

        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            Padding = new Padding(12)
        };
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 46f));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 54f));

        // ===================== TTS SECTION =====================
        var grpTts = new GroupBox
        {
            Text = "1. Text-to-Speech (Metinden Sese)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Padding = new Padding(10)
        };

        var ttsInner = new Panel { Dock = DockStyle.Fill };

        var ttsSettingsBar = new Panel { Dock = DockStyle.Top, Height = 44 };
        var lblVoice = new Label { Text = "Ses:", AutoSize = true, Location = new Point(4, 12), Font = new Font("Segoe UI", 9) };
        _cmbVoices = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(40, 9),
            Width = 240,
            Font = new Font("Segoe UI", 9)
        };
        _cmbVoices.SelectedIndexChanged += (_, _) =>
        {
            if (_cmbVoices.SelectedItem is string voice)
            {
                _ttsService.SelectVoice(voice);
            }
        };

        var lblRate = new Label { Text = "Hız:", AutoSize = true, Location = new Point(296, 12), Font = new Font("Segoe UI", 9) };
        _trkRate = new TrackBar { Minimum = -10, Maximum = 10, Value = 0, TickFrequency = 2, Location = new Point(328, 6), Width = 130, Height = 30 };
        _lblRateVal = new Label { Text = "0", AutoSize = true, Location = new Point(460, 12), Font = new Font("Segoe UI", 9) };
        _trkRate.Scroll += (_, _) =>
        {
            _ttsService.SetRate(_trkRate.Value);
            _lblRateVal.Text = _trkRate.Value.ToString();
        };

        var lblVol = new Label { Text = "Ses Düzeyi:", AutoSize = true, Location = new Point(495, 12), Font = new Font("Segoe UI", 9) };
        _trkVolume = new TrackBar { Minimum = 0, Maximum = 100, Value = 100, TickFrequency = 20, Location = new Point(575, 6), Width = 130, Height = 30 };
        _lblVolVal = new Label { Text = "100%", AutoSize = true, Location = new Point(708, 12), Font = new Font("Segoe UI", 9) };
        _trkVolume.Scroll += (_, _) =>
        {
            _ttsService.SetVolume(_trkVolume.Value);
            _lblVolVal.Text = $"{_trkVolume.Value}%";
        };

        ttsSettingsBar.Controls.AddRange(new Control[]
        {
            lblVoice, _cmbVoices, lblRate, _trkRate, _lblRateVal, lblVol, _trkVolume, _lblVolVal
        });

        var ttsButtonBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 42,
            Padding = new Padding(0, 6, 0, 0)
        };

        _btnSpeak = CreateButton("Başlat (Oku)", Color.FromArgb(22, 163, 74), 120);
        _btnSpeak.Click += (_, _) => _ttsService.SpeakAsync(_rtbTtsInput.Text);

        _btnPauseResume = CreateButton("Duraklat / Devam", Color.FromArgb(217, 119, 6), 145);
        _btnPauseResume.Click += (_, _) => _ttsService.TogglePauseResume();

        _btnStopSpeak = CreateButton("Durdur", Color.FromArgb(220, 38, 38), 100);
        _btnStopSpeak.Click += (_, _) => _ttsService.Stop();

        _btnClearTts = CreateButton("Temizle", Color.FromArgb(100, 116, 139), 100);
        _btnClearTts.Click += (_, _) =>
        {
            _ttsService.Stop();
            _rtbTtsInput.Clear();
        };

        ttsButtonBar.Controls.AddRange(new Control[] { _btnSpeak, _btnPauseResume, _btnStopSpeak, _btnClearTts });

        _rtbTtsInput = new RichTextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f),
            Text = "Merhaba! Bu metin YMH 219 Nesne Tabanlı Programlama dersi Text-to-Speech uygulaması tarafından okunmaktadır."
        };

        ttsInner.Controls.Add(_rtbTtsInput);
        ttsInner.Controls.Add(ttsButtonBar);
        ttsInner.Controls.Add(ttsSettingsBar);
        grpTts.Controls.Add(ttsInner);

        // ===================== STT SECTION =====================
        var grpStt = new GroupBox
        {
            Text = "2. Speech-to-Text (Mikrofondan Metne)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Padding = new Padding(10)
        };

        var sttInner = new Panel { Dock = DockStyle.Fill };

        var sttTopBar = new Panel { Dock = DockStyle.Top, Height = 44 };
        var lblRec = new Label { Text = "Tanıma Motoru:", AutoSize = true, Location = new Point(4, 12), Font = new Font("Segoe UI", 9) };
        _cmbRecognizers = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(108, 9),
            Width = 260,
            Font = new Font("Segoe UI", 9)
        };

        _lblHypothesis = new Label
        {
            Text = "Anlık Algılama: -",
            AutoSize = false,
            Location = new Point(382, 12),
            Size = new Size(460, 22),
            Font = new Font("Segoe UI", 9, FontStyle.Italic),
            ForeColor = Color.FromArgb(37, 99, 235)
        };
        sttTopBar.Controls.AddRange(new Control[] { lblRec, _cmbRecognizers, _lblHypothesis });

        var sttButtonBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 42,
            Padding = new Padding(0, 6, 0, 0)
        };

        _btnStartListen = CreateButton("Dinlemeyi Başlat", Color.FromArgb(37, 99, 235), 140);
        _btnStartListen.Click += (_, _) => StartListening();

        _btnStopListen = CreateButton("Dinlemeyi Durdur", Color.FromArgb(220, 38, 38), 140);
        _btnStopListen.Enabled = false;
        _btnStopListen.Click += (_, _) => StopListening();

        _btnSendToTts = CreateButton("Metni TTS'e Aktar", Color.FromArgb(15, 118, 110), 145);
        _btnSendToTts.Click += (_, _) =>
        {
            if (!string.IsNullOrWhiteSpace(_rtbSttTranscript.Text))
            {
                _rtbTtsInput.Text = _rtbSttTranscript.Text.Trim();
            }
        };

        _btnClearStt = CreateButton("Temizle", Color.FromArgb(100, 116, 139), 95);
        _btnClearStt.Click += (_, _) =>
        {
            _rtbSttTranscript.Clear();
            _lstRecognitionHistory.Items.Clear();
            _lblHypothesis.Text = "Anlık Algılama: -";
        };

        _btnSaveStt = CreateButton(".txt Kaydet", Color.FromArgb(79, 70, 229), 115);
        _btnSaveStt.Click += (_, _) => SaveTranscriptToFile();

        sttButtonBar.Controls.AddRange(new Control[]
        {
            _btnStartListen, _btnStopListen, _btnSendToTts, _btnClearStt, _btnSaveStt
        });

        var sttContentSplit = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 470
        };

        _rtbSttTranscript = new RichTextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f),
            ReadOnly = false
        };

        _lstRecognitionHistory = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 9)
        };

        sttContentSplit.Panel1.Controls.Add(_rtbSttTranscript);
        sttContentSplit.Panel2.Controls.Add(_lstRecognitionHistory);

        sttInner.Controls.Add(sttContentSplit);
        sttInner.Controls.Add(sttButtonBar);
        sttInner.Controls.Add(sttTopBar);
        grpStt.Controls.Add(sttInner);

        mainLayout.Controls.Add(grpTts, 0, 0);
        mainLayout.Controls.Add(grpStt, 0, 1);

        Controls.Add(mainLayout);
        Controls.Add(_lblActiveStatus);
    }

    private static Button CreateButton(string text, Color backColor, int width)
    {
        var btn = new Button
        {
            Text = text,
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Size = new Size(width, 32),
            Margin = new Padding(0, 0, 8, 0)
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private void BindServices()
    {
        _ttsService.StatusChanged += status => RunOnUi(() => SetActiveStatus(status, _ttsService.State == SynthesizerState.Speaking));
        _ttsService.ErrorOccurred += err => RunOnUi(() =>
            MessageBox.Show(err, "Text-to-Speech Bildirimi", MessageBoxButtons.OK, MessageBoxIcon.Warning));

        _sttService.StatusChanged += status => RunOnUi(() =>
        {
            SetActiveStatus(status, _sttService.IsListening);
            _btnStartListen.Enabled = !_sttService.IsListening && _recognizers.Count > 0;
            _btnStopListen.Enabled = _sttService.IsListening;
        });

        _sttService.ErrorOccurred += err => RunOnUi(() =>
            MessageBox.Show(err, "Speech-to-Text Bildirimi", MessageBoxButtons.OK, MessageBoxIcon.Warning));

        _sttService.SpeechHypothesized += text => RunOnUi(() =>
        {
            _lblHypothesis.Text = $"Anlık Algılama: {text}";
        });

        _sttService.SpeechRecognized += item => RunOnUi(() =>
        {
            _rtbSttTranscript.AppendText(item.RecognizedText + " ");
            _rtbSttTranscript.ScrollToCaret();
            _lstRecognitionHistory.Items.Add(item.ToString());
            _lstRecognitionHistory.TopIndex = _lstRecognitionHistory.Items.Count - 1;
            _lblHypothesis.Text = "Anlık Algılama: -";
        });
    }

    private void LoadSpeechResources()
    {
        // Load installed TTS voices
        var voices = _ttsService.GetInstalledVoices();
        _cmbVoices.Items.Clear();
        foreach (string v in voices)
        {
            _cmbVoices.Items.Add(v);
        }

        if (_cmbVoices.Items.Count > 0)
        {
            _cmbVoices.SelectedIndex = 0;
        }

        // Load installed STT recognizers safely (avoids Culture crash on systems without tr-TR recognizer)
        _recognizers = _sttService.GetInstalledRecognizers();
        _cmbRecognizers.Items.Clear();
        int preferredIndex = 0;

        for (int i = 0; i < _recognizers.Count; i++)
        {
            RecognizerInfo info = _recognizers[i];
            _cmbRecognizers.Items.Add($"{info.Name} ({info.Culture.Name})");
            if (info.Culture.Equals(CultureInfo.CurrentCulture))
            {
                preferredIndex = i;
            }
        }

        if (_recognizers.Count > 0)
        {
            _cmbRecognizers.SelectedIndex = preferredIndex;
        }
        else
        {
            _cmbRecognizers.Items.Add("Yüklü konuşma tanıma motoru bulunamadı");
            _cmbRecognizers.SelectedIndex = 0;
            _btnStartListen.Enabled = false;
            SetActiveStatus("Uyarı: Windows SAPI konuşma tanıma motoru yüklü değil (TTS kullanılabilir).", false);
        }
    }

    private void StartListening()
    {
        if (_recognizers.Count == 0 || _cmbRecognizers.SelectedIndex < 0)
        {
            _sttService.StartListening(null);
            return;
        }

        RecognizerInfo selected = _recognizers[_cmbRecognizers.SelectedIndex];
        bool started = _sttService.StartListening(selected);
        _btnStartListen.Enabled = !started;
        _btnStopListen.Enabled = started;
    }

    private void StopListening()
    {
        _sttService.StopListening();
        _btnStartListen.Enabled = _recognizers.Count > 0;
        _btnStopListen.Enabled = false;
    }

    private void SaveTranscriptToFile()
    {
        if (string.IsNullOrWhiteSpace(_rtbSttTranscript.Text) && _lstRecognitionHistory.Items.Count == 0)
        {
            MessageBox.Show("Kaydedilecek metin bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"speech_transcript_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("=== Dönüştürülen Metin ===");
                sb.AppendLine(_rtbSttTranscript.Text.Trim());
                sb.AppendLine();
                sb.AppendLine("=== Zaman Damgalı Tanıma Geçmişi ===");
                foreach (object item in _lstRecognitionHistory.Items)
                {
                    sb.AppendLine(item.ToString());
                }

                File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Metin başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void SetActiveStatus(string status, bool isBusy)
    {
        _lblActiveStatus.Text = $"Aktif İşlem: {status}";
        _lblActiveStatus.BackColor = isBusy ? Color.FromArgb(15, 118, 110) : Color.FromArgb(30, 41, 59);
    }

    private void RunOnUi(Action action)
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(action);
        }
        else
        {
            action();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _ttsService.Dispose();
        _sttService.Dispose();
        base.OnFormClosing(e);
    }
}
