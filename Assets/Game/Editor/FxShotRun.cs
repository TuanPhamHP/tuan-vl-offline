using UnityEditor;
using UnityEditor.SceneManagement;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Chụp hiệu ứng chiêu bằng Unity nền, không cần build: mở scene, vào play mode; DevShot đọc tham số -lk-fx trên dòng lệnh của
    /// Editor, tung lần lượt từng chiêu, chụp rồi gọi EditorApplication.Exit. Ví dụ (luôn chạy trong vùng giới hạn RAM, claude.unity.md):
    /// Unity -batchmode -projectPath . -executeMethod LacKiem.EditorTools.FxShotRun.Run -lk-fx /tmp/fx -lk-slot 9 [-lk-fxonly dg_tichduong] [-lk-fxlv 2]
    /// </summary>
    public static class FxShotRun
    {
        public static void Run()
        {
            // Bộ model thử nghiệm dựng trước khi vào play mode (lúc đang chơi thì các script nhập hoãn lại)
            TrialKitImport.BuildNow();
            EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
            EditorApplication.EnterPlaymode();
        }
    }
}
