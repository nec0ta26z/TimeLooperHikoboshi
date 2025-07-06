using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // シングルトンのインスタンス
    public static AudioManager Instance { get; private set; }

    // AudioSourceは一つあればOK。Startで自動取得
    private AudioSource audioSource;

    // 各SE用の AudioClip
    [Header("サウンドエフェクト")]
    public AudioClip buttonSE;
    public AudioClip playerdieSE;
    public AudioClip gunSE;
    public AudioClip enemydieSE;

    private void Awake()
    {
        // シングルトンの設定
        if (Instance != null && Instance != this)
        {
            // 既にインスタンスが存在する場合、重複するオブジェクトを破棄
            Destroy(gameObject);
        }
        else
        {
            // このインスタンスをシングルトンとして設定
            Instance = this;
            // シーンを跨いでも破棄されないようにする場合（オプション）
            // ゲーム開始時に一度だけ生成され、ゲーム終了まで存在させたい場合に便利です
            DontDestroyOnLoad(gameObject);
        }

        // AudioSourceを自動で取得
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            // AudioSourceがアタッチされていない場合は追加する
            audioSource = gameObject.AddComponent<AudioSource>();
            Debug.LogWarning("AudioManager: AudioSourceコンポーネントがありませんでした。自動で追加しました。", this);
        }
    }

    // どのSEでも再生できる汎用メソッド
    public void PlaySE(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning("AudioManager: AudioSourceまたはAudioClipが設定されていません。", this);
        }
    }

    // 各SEを再生する具体的なメソッド（Optional）
    // PlaySE()を使えば不要ですが、可読性のため残すこともできます
    public void PlayPlayerDieSE()
    {
        PlaySE(playerdieSE);
    }

    public void PlayGunSE()
    {
        PlaySE(gunSE);
    }

    public void PlayButtonSE()
    {
        PlaySE(buttonSE);
    }

    public void PlayEnemyDieSE()
    {
        PlaySE(enemydieSE);
    }
}