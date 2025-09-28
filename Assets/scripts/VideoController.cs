using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public VideoPlayer videoPlayer;
    public RawImage buttonDisplay;
    public Texture playImage;
    public Texture stopImage;
    public void PlayPauseVideo()
    {
        if (videoPlayer != null)
        {
            if (videoPlayer.isPlaying)
            {
                videoPlayer.Pause();
                ChangePlayButtonImage(playImage);
                return;
            }
            ChangePlayButtonImage(stopImage);
            videoPlayer.Play();
        }
    }
    public void ChangePlayButtonImage(Texture image)
    {
        buttonDisplay.texture = image;
    }
    public void ResetVideo()
    {
        if (videoPlayer == null) return;
        videoPlayer.Stop();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //show button display
        buttonDisplay.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        buttonDisplay.enabled = false;
    }
}
