using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public double musicDuration;
    public double goalTime;
    public AudioClip[] clips;
    public AudioClip currentClip;

    [SerializeField]
    public AudioSource [] audioSources;

    public int audioSourceIndex = 0;

    /*
    void OnPlayMusic()
    {
        goalTime = AudioSettings.dspTime + 1.0f;

        audioSource.clip = currentClip;
        audioSource.PlayScheduled(goalTime);

        musicDuration = (double)currentClip.samples / currentClip.frequency;
        goalTime = goalTime + musicDuration;
    }*/

    // Update is called once per frame
    void Update()
    {
        if(AudioSettings.dspTime > goalTime - 1.0f)
        {
            PlayScheduledClip();
        }
    }

    private void PlayScheduledClip()
    {
        //AudioClip currentClip = clips[audioSourceIndex];
        audioSources[audioSourceIndex].clip = currentClip;
            audioSources[audioSourceIndex].PlayScheduled(goalTime);

            musicDuration = (double)currentClip.samples / currentClip.frequency;
            goalTime = goalTime + musicDuration;

            audioSourceIndex = 1 - audioSourceIndex;
    }

    }
