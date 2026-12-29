using UnityEngine;

namespace WizWorld
{
    /// <summary>Makes simple placeholder sounds in code, so no audio files are needed yet.</summary>
    public class SpellSounds : MonoBehaviour
    {
        const int Rate = 44100;

        // A rising scale. The right order of stones plays it from bottom to top.
        static readonly float[] Scale = { 261.6f, 293.7f, 329.6f, 392f, 440f, 523.3f, 587.3f, 659.3f };

        AudioSource notes;
        AudioSource hum;
        AudioClip[] noteClips;
        AudioClip sourClip;

        void Awake()
        {
            notes = gameObject.AddComponent<AudioSource>();
            notes.playOnAwake = false;

            hum = gameObject.AddComponent<AudioSource>();
            hum.playOnAwake = false;
            hum.loop = true;
            hum.clip = Tone("Hum", 1f, false, 55f, 110f); // whole cycles, so it loops cleanly

            noteClips = new AudioClip[Scale.Length];
            for (int i = 0; i < Scale.Length; i++)
                noteClips[i] = Tone("Note " + i, 1.6f, true, Scale[i], Scale[i] * 2f);
            sourClip = Tone("Sour", 1.1f, true, 185f, 196f);
        }

        public void PlayNote(int step, float volume)
        {
            notes.PlayOneShot(noteClips[Mathf.Clamp(step, 0, noteClips.Length - 1)], volume);
        }

        public void PlaySour() { notes.PlayOneShot(sourClip, 0.6f); }

        /// <summary>The low rumble while a stone rises. 0 is silent.</summary>
        public void Hum(float amount)
        {
            hum.volume = amount * 0.5f;
            if (amount > 0f && !hum.isPlaying) hum.Play();
            else if (amount <= 0f && hum.isPlaying) hum.Stop();
        }

        static AudioClip Tone(string label, float seconds, bool fades, float first, float second)
        {
            int count = Mathf.RoundToInt(seconds * Rate);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)Rate;
                float wave = 0.6f * Mathf.Sin(2f * Mathf.PI * first * t) + 0.35f * Mathf.Sin(2f * Mathf.PI * second * t);
                float shape = fades ? Mathf.Clamp01(t * 80f) * Mathf.Exp(-3f * t) * Mathf.Clamp01((seconds - t) * 20f) : 1f;
                data[i] = wave * shape * 0.6f;
            }
            AudioClip clip = AudioClip.Create(label, count, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
