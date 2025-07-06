using UnityEngine;
using UnityEngine.SceneManagement; // SceneManagerを使用する場合は必要

public class BgmManager : MonoBehaviour
{
    // シングルトンのインスタンス
    public static BgmManager Instance { get; private set; }

    // BGMを再生するためのAudioSource
    private AudioSource audioSource;

    // 再生したいBGMのAudioClip
    public AudioClip backgroundMusicClip;

    private void Awake()
    {
        // シングルトンの設定
        // 既にインスタンスが存在し、それが自分自身でなければ、この新しいオブジェクトを破棄する
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            Debug.Log("BgmManager: 既にインスタンスが存在するため、この新しいBgmManagerを破棄しました。");
        }
        else
        {
            // このインスタンスをシングルトンとして設定
            Instance = this;
            // シーンを遷移してもオブジェクトが消えないようにする
            DontDestroyOnLoad(gameObject);
            Debug.Log("BgmManager: シングルトンとして設定し、DontDestroyOnLoadを適用しました。");

            // AudioSourceコンポーネントを取得または追加
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                Debug.LogWarning("BgmManager: AudioSourceコンポーネントがありませんでした。自動で追加しました。", this);
            }

            // BGMの初期設定と再生
            if (backgroundMusicClip != null && !audioSource.isPlaying) // 既に再生中でなければ再生
            {
                audioSource.clip = backgroundMusicClip;
                audioSource.loop = true; // BGMをループ再生する
                audioSource.Play();
                Debug.Log("BGMを再生しました。");
            }
            else if (backgroundMusicClip == null)
            {
                Debug.LogWarning("BgmManager: backgroundMusicClipが設定されていません。");
            }
        }
    }

    // BGMを変更・再生するパブリックメソッド (必要であれば)
    public void PlayBGM(AudioClip newClip)
    {
        if (audioSource == null)
        {
            Debug.LogError("BgmManager: AudioSourceがありません。");
            return;
        }

        if (audioSource.clip != newClip) // 現在のBGMと異なる場合のみ変更
        {
            audioSource.clip = newClip;
            audioSource.Play();
            Debug.Log("BGMを " + newClip.name + " に変更し再生しました。");
        }
        else if (!audioSource.isPlaying) // 同じBGMでも再生中でなければ再生
        {
            audioSource.Play();
            Debug.Log("BGMを再開しました。");
        }
    }

    public void StopBGM()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
            Debug.Log("BGMを停止しました。");
        }
    }
}