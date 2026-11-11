using System;
using System.Collections;
using System.Diagnostics;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace GestureEngine
{
    public class NovaMultilingualAI : MonoBehaviour
    {
        public static NovaMultilingualAI Instance { get; private set; }

        // ============================================================
        // RECORDING
        // ============================================================

        [Header("Fast Recording")]
        [SerializeField]
        private int recordingLengthSeconds = 2;

        [SerializeField]
        private int sampleRate = 16000;

        [SerializeField]
        private float minimumRecordingSeconds = 0.25f;

        // ============================================================
        // BACKEND
        // ============================================================

        [Header("Backend")]
        [SerializeField]
        private string transcriptionUrl =
            "http://127.0.0.1:8000/transcribe";

        [SerializeField]
        private string aiUrl =
            "http://127.0.0.1:8000/ai";

        // ============================================================
        // LISTENING
        // ============================================================

        [Header("Listening")]
        [SerializeField]
        private bool automaticallyListenAfterNova = true;

        [SerializeField]
        private bool continueListening = true;

        [SerializeField]
        private float restartDelay = 0.05f;

        // ============================================================
        // NETWORK
        // ============================================================

        [Header("Network")]
        [SerializeField]
        private int transcriptionTimeout = 8;

        [SerializeField]
        private int aiTimeout = 12;

        // ============================================================
        // DEBUG / TIMING
        // ============================================================

        [Header("Timing Diagnostics")]
        [SerializeField]
        private bool showTimingLogs = true;

        [SerializeField]
        private bool showNormalLogs = true;

        // ============================================================
        // INTERNAL STATE
        // ============================================================

        private AudioClip _recording;

        private string _microphoneDevice;

        private bool _isListening;

        private bool _isProcessing;

        private bool _restartPending;

        private float _recordingStartedTime;

        private float _transcriptionStartedTime;

        private float _aiStartedTime;

        private float _totalRequestStartedTime;

        private Coroutine _processingCoroutine;

        // ============================================================
        // PUBLIC STATUS
        // ============================================================

        public bool IsListening
        {
            get
            {
                return _isListening;
            }
        }

        public bool IsProcessing()
        {
            return _isProcessing;
        }

        // ============================================================
        // AWAKE
        // ============================================================

        private void Awake()
        {
            if (Instance != null &&
                Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        // ============================================================
        // START
        // ============================================================

        private void Start()
        {
            FindMicrophone();

            Log(
                "[Nova AI] READY - Fast response mode"
            );
        }

        // ============================================================
        // MICROPHONE
        // ============================================================

        private void FindMicrophone()
        {
            if (Microphone.devices == null ||
                Microphone.devices.Length == 0)
            {
                _microphoneDevice = null;

                UnityEngine.Debug.LogWarning(
                    "[Nova AI] No microphone detected."
                );

                return;
            }

            _microphoneDevice =
                Microphone.devices[0];

            Log(
                "[Nova AI] Microphone: " +
                _microphoneDevice
            );
        }

        // ============================================================
        // START NOVA LISTENING
        // ============================================================

        public void StartNovaListening()
        {
            if (!IsNovaActive())
            {
                Log(
                    "[Nova AI] Nova is not active."
                );

                return;
            }

            if (!automaticallyListenAfterNova)
            {
                return;
            }

            StartListening();
        }

        // ============================================================
        // START LISTENING
        // ============================================================

        public void StartListening()
        {
            if (!IsNovaActive())
            {
                return;
            }

            if (_isListening)
            {
                return;
            }

            if (_isProcessing)
            {
                return;
            }

            if (_restartPending)
            {
                return;
            }

            if (string.IsNullOrEmpty(
                _microphoneDevice))
            {
                FindMicrophone();

                if (string.IsNullOrEmpty(
                    _microphoneDevice))
                {
                    UnityEngine.Debug.LogWarning(
                        "[Nova AI] No microphone available."
                    );

                    return;
                }
            }

            try
            {
                _recording =
                    Microphone.Start(
                        _microphoneDevice,
                        false,
                        recordingLengthSeconds,
                        sampleRate
                    );

                if (_recording == null)
                {
                    UnityEngine.Debug.LogError(
                        "[Nova AI] Microphone.Start returned null."
                    );

                    return;
                }

                _recordingStartedTime =
                    Time.unscaledTime;

                _totalRequestStartedTime =
                    Time.unscaledTime;

                _isListening = true;

                Log(
                    "[Nova AI] Listening..."
                );

                Timing(
                    "[Nova TIMING] Recording started."
                );
            }
            catch (Exception ex)
            {
                _isListening = false;

                UnityEngine.Debug.LogError(
                    "[Nova AI] Microphone error: " +
                    ex.Message
                );
            }
        }

        // ============================================================
        // UPDATE
        // ============================================================

        private void Update()
        {
            if (!IsNovaActive())
            {
                return;
            }

            if (!_isListening)
            {
                return;
            }

            if (_isProcessing)
            {
                return;
            }

            if (_recording == null)
            {
                StopCurrentRecording();
                return;
            }

            float elapsed =
                Time.unscaledTime -
                _recordingStartedTime;

            if (elapsed <
                minimumRecordingSeconds)
            {
                return;
            }

            bool microphoneFinished =
                !Microphone.IsRecording(
                    _microphoneDevice
                );

            if (microphoneFinished)
            {
                ProcessCurrentRecording();
                return;
            }

            if (elapsed >=
                recordingLengthSeconds)
            {
                ProcessCurrentRecording();
            }
        }

        // ============================================================
        // PROCESS RECORDING
        // ============================================================

        private void ProcessCurrentRecording()
        {
            if (!_isListening)
            {
                return;
            }

            if (_isProcessing)
            {
                return;
            }

            _isListening = false;
            _isProcessing = true;

            float recordingTime =
                Time.unscaledTime -
                _recordingStartedTime;

            Timing(
                "[Nova TIMING] Recording finished: " +
                recordingTime.ToString("F2") +
                " sec"
            );

            StopMicrophone();

            if (_recording == null)
            {
                FinishProcessing();
                return;
            }

            AudioClip clip =
                _recording;

            _recording = null;

            if (_processingCoroutine != null)
            {
                StopCoroutine(
                    _processingCoroutine
                );
            }

            _processingCoroutine =
                StartCoroutine(
                    ProcessRecordingCoroutine(
                        clip
                    )
                );
        }

        // ============================================================
        // TRANSCRIPTION
        // ============================================================

        private IEnumerator ProcessRecordingCoroutine(
            AudioClip clip)
        {
            byte[] wavData = null;

            float wavStart =
                Time.unscaledTime;

            try
            {
                wavData =
                    ConvertAudioClipToWav(
                        clip
                    );
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError(
                    "[Nova AI] WAV conversion failed: " +
                    ex.Message
                );

                FinishProcessing();
                yield break;
            }

            float wavTime =
                Time.unscaledTime -
                wavStart;

            Timing(
                "[Nova TIMING] WAV conversion: " +
                wavTime.ToString("F3") +
                " sec"
            );

            if (wavData == null ||
                wavData.Length == 0)
            {
                Log(
                    "[Nova AI] Empty recording."
                );

                FinishProcessing();
                yield break;
            }

            _transcriptionStartedTime =
                Time.unscaledTime;

            Timing(
                "[Nova TIMING] Sending audio to transcription..."
            );

            using (
                UnityWebRequest request =
                    new UnityWebRequest(
                        transcriptionUrl,
                        UnityWebRequest.kHttpVerbPOST
                    )
            )
            {
                request.uploadHandler =
                    new UploadHandlerRaw(
                        wavData
                    );

                request.downloadHandler =
                    new DownloadHandlerBuffer();

                request.SetRequestHeader(
                    "Content-Type",
                    "audio/wav"
                );

                request.timeout =
                    transcriptionTimeout;

                yield return
                    request.SendWebRequest();

                float transcriptionTime =
                    Time.unscaledTime -
                    _transcriptionStartedTime;

                Timing(
                    "[Nova TIMING] Transcription: " +
                    transcriptionTime.ToString("F2") +
                    " sec"
                );

                if (request.result !=
                    UnityWebRequest.Result.Success)
                {
                    UnityEngine.Debug.LogError(
                        "[Nova AI] Transcription failed: " +
                        request.error
                    );

                    FinishProcessing();
                    yield break;
                }

                string transcript =
                    ExtractJsonText(
                        request.downloadHandler.text
                    );

                if (string.IsNullOrWhiteSpace(
                    transcript))
                {
                    Log(
                        "[Nova AI] No speech detected."
                    );

                    FinishProcessing();
                    yield break;
                }

                transcript =
                    transcript.Trim();

                Log(
                    "[Nova AI] You said: " +
                    transcript
                );

                yield return
                    StartCoroutine(
                        SendQuestionToAI(
                            transcript
                        )
                    );
            }
        }

        // ============================================================
        // AI REQUEST
        // ============================================================

        private IEnumerator SendQuestionToAI(
            string transcript)
        {
            if (string.IsNullOrWhiteSpace(
                transcript))
            {
                FinishProcessing();
                yield break;
            }

            string json =
                "{\"text\":\"" +
                EscapeJson(
                    transcript
                ) +
                "\"}";

            byte[] body =
                Encoding.UTF8.GetBytes(
                    json
                );

            _aiStartedTime =
                Time.unscaledTime;

            Timing(
                "[Nova TIMING] Sending question to AI..."
            );

            using (
                UnityWebRequest request =
                    new UnityWebRequest(
                        aiUrl,
                        UnityWebRequest.kHttpVerbPOST
                    )
            )
            {
                request.uploadHandler =
                    new UploadHandlerRaw(
                        body
                    );

                request.downloadHandler =
                    new DownloadHandlerBuffer();

                request.SetRequestHeader(
                    "Content-Type",
                    "application/json"
                );

                request.timeout =
                    aiTimeout;

                yield return
                    request.SendWebRequest();

                float aiTime =
                    Time.unscaledTime -
                    _aiStartedTime;

                Timing(
                    "[Nova TIMING] AI response: " +
                    aiTime.ToString("F2") +
                    " sec"
                );

                if (request.result !=
                    UnityWebRequest.Result.Success)
                {
                    UnityEngine.Debug.LogError(
                        "[Nova AI] AI request failed: " +
                        request.error
                    );

                    FinishProcessing();
                    yield break;
                }

                string response =
                    ExtractJsonResponse(
                        request.downloadHandler.text
                    );

                if (string.IsNullOrWhiteSpace(
                    response))
                {
                    Log(
                        "[Nova AI] AI returned no response."
                    );

                    FinishProcessing();
                    yield break;
                }

                response =
                    response.Trim();

                Log(
                    "[Nova AI] AI response: " +
                    response
                );

                float totalTime =
                    Time.unscaledTime -
                    _totalRequestStartedTime;

                Timing(
                    "[Nova TIMING] Total response time: " +
                    totalTime.ToString("F2") +
                    " sec"
                );

                // ====================================================
                // SPEAK
                // ====================================================

                if (VoiceAIAssistant.Instance != null)
                {
                    float speechStart =
                        Time.unscaledTime;

                    VoiceAIAssistant.Instance.SpeakText(
                        response
                    );

                    Timing(
                        "[Nova TIMING] TTS triggered after: " +
                        (
                            Time.unscaledTime -
                            speechStart
                        ).ToString("F3") +
                        " sec"
                    );
                }
                else
                {
                    UnityEngine.Debug.LogWarning(
                        "[Nova AI] VoiceAIAssistant not found."
                    );
                }
            }

            FinishProcessing();
        }

        // ============================================================
        // FINISH
        // ============================================================

        private void FinishProcessing()
        {
            _isProcessing = false;

            _processingCoroutine = null;

            if (!IsNovaActive())
            {
                return;
            }

            if (!continueListening)
            {
                return;
            }

            if (_restartPending)
            {
                return;
            }

            _restartPending = true;

            StartCoroutine(
                RestartListeningCoroutine()
            );
        }

        // ============================================================
        // FAST RESTART
        // ============================================================

        private IEnumerator RestartListeningCoroutine()
        {
            yield return
                new WaitForSecondsRealtime(
                    restartDelay
                );

            _restartPending = false;

            if (!IsNovaActive())
            {
                yield break;
            }

            if (_isProcessing)
            {
                yield break;
            }

            StartListening();
        }

        // ============================================================
        // STOP LISTENING
        // ============================================================

        public void StopListening()
        {
            _isListening = false;
            _isProcessing = false;
            _restartPending = false;

            if (_processingCoroutine != null)
            {
                StopCoroutine(
                    _processingCoroutine
                );

                _processingCoroutine = null;
            }

            StopMicrophone();

            _recording = null;

            Log(
                "[Nova AI] Listening stopped."
            );
        }

        // ============================================================
        // COMPATIBILITY WITH NOVA WAKE WORD
        // ============================================================

        public void StopNovaListening()
        {
            StopListening();
        }

        // ============================================================
        // STOP CURRENT RECORDING
        // ============================================================

        private void StopCurrentRecording()
        {
            _isListening = false;

            StopMicrophone();

            _recording = null;
        }

        // ============================================================
        // STOP MICROPHONE
        // ============================================================

        private void StopMicrophone()
        {
            try
            {
                if (!string.IsNullOrEmpty(
                    _microphoneDevice))
                {
                    if (Microphone.IsRecording(
                        _microphoneDevice))
                    {
                        Microphone.End(
                            _microphoneDevice
                        );
                    }
                }
            }
            catch
            {
                // Ignore microphone shutdown errors.
            }
        }

        // ============================================================
        // NOVA ACTIVE
        // ============================================================

        private bool IsNovaActive()
        {
            if (NovaWakeWord.Instance == null)
            {
                return false;
            }

            return
                NovaWakeWord.Instance.IsNovaActive();
        }

        // ============================================================
        // TRANSCRIPTION JSON
        // ============================================================

        private string ExtractJsonText(
            string json)
        {
            if (string.IsNullOrWhiteSpace(
                json))
            {
                return "";
            }

            string value =
                ExtractJsonField(
                    json,
                    "text"
                );

            if (!string.IsNullOrWhiteSpace(
                value))
            {
                return value;
            }

            value =
                ExtractJsonField(
                    json,
                    "transcript"
                );

            if (!string.IsNullOrWhiteSpace(
                value))
            {
                return value;
            }

            value =
                ExtractJsonField(
                    json,
                    "response"
                );

            return value;
        }

        // ============================================================
        // AI JSON
        // ============================================================

        private string ExtractJsonResponse(
            string json)
        {
            if (string.IsNullOrWhiteSpace(
                json))
            {
                return "";
            }

            string value =
                ExtractJsonField(
                    json,
                    "response"
                );

            if (!string.IsNullOrWhiteSpace(
                value))
            {
                return value;
            }

            value =
                ExtractJsonField(
                    json,
                    "answer"
                );

            if (!string.IsNullOrWhiteSpace(
                value))
            {
                return value;
            }

            value =
                ExtractJsonField(
                    json,
                    "text"
                );

            return value;
        }

        // ============================================================
        // JSON FIELD PARSER
        // ============================================================

        private string ExtractJsonField(
            string json,
            string field)
        {
            string search =
                "\"" + field + "\"";

            int keyIndex =
                json.IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase
                );

            if (keyIndex < 0)
            {
                return "";
            }

            int colonIndex =
                json.IndexOf(
                    ':',
                    keyIndex +
                    search.Length
                );

            if (colonIndex < 0)
            {
                return "";
            }

            int start =
                colonIndex + 1;

            while (
                start < json.Length &&
                char.IsWhiteSpace(
                    json[start]))
            {
                start++;
            }

            if (start >= json.Length)
            {
                return "";
            }

            if (json[start] != '"')
            {
                return "";
            }

            start++;

            StringBuilder result =
                new StringBuilder();

            bool escaped = false;

            for (
                int i = start;
                i < json.Length;
                i++)
            {
                char c =
                    json[i];

                if (escaped)
                {
                    switch (c)
                    {
                        case '"':
                            result.Append('"');
                            break;

                        case '\\':
                            result.Append('\\');
                            break;

                        case '/':
                            result.Append('/');
                            break;

                        case 'n':
                            result.Append('\n');
                            break;

                        case 'r':
                            result.Append('\r');
                            break;

                        case 't':
                            result.Append('\t');
                            break;

                        case 'b':
                            result.Append('\b');
                            break;

                        case 'f':
                            result.Append('\f');
                            break;

                        default:
                            result.Append(c);
                            break;
                    }

                    escaped = false;

                    continue;
                }

                if (c == '\\')
                {
                    escaped = true;
                    continue;
                }

                if (c == '"')
                {
                    break;
                }

                result.Append(c);
            }

            return result.ToString();
        }

        // ============================================================
        // ESCAPE JSON
        // ============================================================

        private string EscapeJson(
            string value)
        {
            if (string.IsNullOrEmpty(
                value))
            {
                return "";
            }

            return value
                .Replace(
                    "\\",
                    "\\\\"
                )
                .Replace(
                    "\"",
                    "\\\""
                )
                .Replace(
                    "\r",
                    "\\r"
                )
                .Replace(
                    "\n",
                    "\\n"
                )
                .Replace(
                    "\t",
                    "\\t"
                );
        }

        // ============================================================
        // AUDIO CLIP TO WAV
        // ============================================================

        private byte[] ConvertAudioClipToWav(
            AudioClip clip)
        {
            if (clip == null)
            {
                return null;
            }

            int sampleCount =
                clip.samples *
                clip.channels;

            float[] samples =
                new float[sampleCount];

            clip.GetData(
                samples,
                0
            );

            int dataLength =
                samples.Length * 2;

            int fileLength =
                44 + dataLength;

            byte[] bytes =
                new byte[fileLength];

            int clipSampleRate =
                clip.frequency;

            int channels =
                clip.channels;

            // RIFF
            WriteString(
                bytes,
                0,
                "RIFF"
            );

            WriteInt(
                bytes,
                4,
                fileLength - 8
            );

            WriteString(
                bytes,
                8,
                "WAVE"
            );

            // fmt
            WriteString(
                bytes,
                12,
                "fmt "
            );

            WriteInt(
                bytes,
                16,
                16
            );

            WriteShort(
                bytes,
                20,
                1
            );

            WriteShort(
                bytes,
                22,
                (short)channels
            );

            WriteInt(
                bytes,
                24,
                clipSampleRate
            );

            int byteRate =
                clipSampleRate *
                channels *
                2;

            WriteInt(
                bytes,
                28,
                byteRate
            );

            short blockAlign =
                (short)(
                    channels * 2
                );

            WriteShort(
                bytes,
                32,
                blockAlign
            );

            WriteShort(
                bytes,
                34,
                16
            );

            // data
            WriteString(
                bytes,
                36,
                "data"
            );

            WriteInt(
                bytes,
                40,
                dataLength
            );

            int offset = 44;

            for (
                int i = 0;
                i < samples.Length;
                i++)
            {
                float sample =
                    Mathf.Clamp(
                        samples[i],
                        -1f,
                        1f
                    );

                short value =
                    (short)(
                        sample *
                        32767f
                    );

                bytes[offset++] =
                    (byte)(
                        value & 0xff
                    );

                bytes[offset++] =
                    (byte)(
                        (value >> 8) &
                        0xff
                    );
            }

            return bytes;
        }

        // ============================================================
        // WRITE STRING
        // ============================================================

        private void WriteString(
            byte[] bytes,
            int offset,
            string value)
        {
            for (
                int i = 0;
                i < value.Length;
                i++)
            {
                bytes[offset + i] =
                    (byte)value[i];
            }
        }

        // ============================================================
        // WRITE INT
        // ============================================================

        private void WriteInt(
            byte[] bytes,
            int offset,
            int value)
        {
            bytes[offset] =
                (byte)(
                    value & 0xff
                );

            bytes[offset + 1] =
                (byte)(
                    (value >> 8) &
                    0xff
                );

            bytes[offset + 2] =
                (byte)(
                    (value >> 16) &
                    0xff
                );

            bytes[offset + 3] =
                (byte)(
                    (value >> 24) &
                    0xff
                );
        }

        // ============================================================
        // WRITE SHORT
        // ============================================================

        private void WriteShort(
            byte[] bytes,
            int offset,
            short value)
        {
            bytes[offset] =
                (byte)(
                    value & 0xff
                );

            bytes[offset + 1] =
                (byte)(
                    (value >> 8) &
                    0xff
                );
        }

        // ============================================================
        // NORMAL LOG
        // ============================================================

        private void Log(
            string message)
        {
            if (showNormalLogs)
            {
                UnityEngine.Debug.Log(
                    message
                );
            }
        }

        // ============================================================
        // TIMING LOG
        // ============================================================

        private void Timing(
            string message)
        {
            if (showTimingLogs)
            {
                UnityEngine.Debug.Log(
                    message
                );
            }
        }

        // ============================================================
        // DISABLE
        // ============================================================

        private void OnDisable()
        {
            StopListening();
        }

        // ============================================================
        // DESTROY
        // ============================================================

        private void OnDestroy()
        {
            StopMicrophone();

            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}