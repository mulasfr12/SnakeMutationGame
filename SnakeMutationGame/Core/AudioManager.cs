using System;
using Microsoft.Xna.Framework.Audio;

namespace SnakeMutationGame.Core
{
    // Generates all game sounds procedurally from PCM data — no audio files needed.
    public class AudioManager
    {
        private const int SampleRate = 22050;

        private readonly SoundEffect _eatRegular;
        private readonly SoundEffect _eatSpecial;
        private readonly SoundEffect _gameOver;
        private readonly SoundEffect _mutation;
        private readonly SoundEffect _warningTick;

        public bool IsMuted { get; set; } = false;

        public AudioManager()
        {
            // Short high beep — eating regular food
            _eatRegular  = Build(0.09f, t => Sine(880f, t) * FadeOut(t, 0.09f) * 0.45f);

            // Two-note chirp — eating special food
            _eatSpecial  = Build(0.16f, t =>
                (t < 0.08f
                    ? Sine(880f, t) * FadeOut(t, 0.08f)
                    : Sine(1100f, t) * FadeOut(t - 0.08f, 0.08f)) * 0.45f);

            // Descending sweep — game over
            _gameOver    = Build(0.7f, t => Sweep(400f, 80f, t, 0.7f) * SoftEnvelope(t, 0.7f) * 0.5f);

            // Rising sweep — map mutation
            _mutation    = Build(0.3f, t => Sweep(300f, 780f, t, 0.3f) * SoftEnvelope(t, 0.3f) * 0.5f);

            // Short alert ping — warning countdown tick
            _warningTick = Build(0.08f, t => Sine(520f, t) * FadeOut(t, 0.08f) * 0.35f);
        }

        public void PlayEat()         => Play(_eatRegular);
        public void PlayEatSpecial()  => Play(_eatSpecial);
        public void PlayGameOver()    => Play(_gameOver);
        public void PlayMutation()    => Play(_mutation);
        public void PlayWarningTick() => Play(_warningTick);

        public void ToggleMute() => IsMuted = !IsMuted;

        // -----------------------------------------------------------------------
        // Internals
        // -----------------------------------------------------------------------
        private void Play(SoundEffect sfx)
        {
            if (!IsMuted) sfx?.Play();
        }

        // Build a SoundEffect from a per-sample lambda (t = time in seconds, returns -1..1)
        private static SoundEffect Build(float durationSec, Func<float, float> sample)
        {
            int count = (int)(SampleRate * durationSec);
            var data  = new byte[count * 2]; // 16-bit mono

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float v = Math.Clamp(sample(t), -1f, 1f);
                short s = (short)(v * 32767f);
                data[i * 2]     = (byte)(s & 0xFF);
                data[i * 2 + 1] = (byte)(s >> 8);
            }

            return new SoundEffect(data, SampleRate, AudioChannels.Mono);
        }

        // Pure sine at given frequency
        private static float Sine(float hz, float t) =>
            (float)Math.Sin(2 * Math.PI * hz * t);

        // Linear fade-out envelope over duration
        private static float FadeOut(float t, float duration) =>
            Math.Max(0f, 1f - t / duration);

        // Soft bell-shaped envelope (ramp-up then ramp-down)
        private static float SoftEnvelope(float t, float duration)
        {
            float ramp = 0.1f;
            if (t < ramp) return t / ramp;
            return FadeOut(t - ramp, duration - ramp);
        }

        // Frequency sweep from hz0 → hz1 over duration (correct chirp using integrated phase)
        private static float Sweep(float hz0, float hz1, float t, float duration)
        {
            double phase = 2 * Math.PI * (hz0 * t + (hz1 - hz0) * t * t / (2.0 * duration));
            return (float)Math.Sin(phase);
        }
    }
}
