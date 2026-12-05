using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ReverieSaga
{
    // Presentation-only presets. Combat data and saves belong to the dungeon trial.
    internal sealed class DungeonAnimationLab : EditorWindow
    {
        static readonly (string label, string effect, bool cast)[] Actions =
        {
            ("검 · 베기", "slash", false),
            ("검 · 칼자루 치기", "pommel", false),
            ("창 · 찌르기", "pommel", false),
            ("창 · 정밀 찌르기", "pommel", false),
            ("망치 · 내려치기", "crush", false),
            ("망치 · 충격 강타", "crush", false),
            ("낙뢰", "lightning", true),
            ("얼음 결정", "ice", true),
            ("화염 폭발", "fire", true),
            ("돌풍", "wind", true),
        };

        Dungeon2DPreview preview;
        Font font;
        bool failed;
        bool guardSkin;
        bool adventurerSword;
        string currentAction;
        Vector2 scroll;

        [MenuItem("Reverie/2D 석굴 전투 연출 테스트")]
        static void Open()
        {
            var window = GetWindow<DungeonAnimationLab>();
            window.minSize = new Vector2(460, 405);
            window.titleContent = new GUIContent("2D 석굴 · 연출 테스트");
        }

        void OnInspectorUpdate() => Repaint();
        void OnEnable() => EditorApplication.update += RepaintWhilePlaying;

        void RepaintWhilePlaying()
        {
            if (preview?.IsPlaying(EditorApplication.timeSinceStartup) ?? false)
                Repaint();
        }

        void OnGUI()
        {
            if (font == null)
                font = Font.CreateDynamicFontFromOSFont("Malgun Gothic", 14);
            var text = new GUIStyle(EditorStyles.label) { font = font };
            var button = new GUIStyle(GUI.skin.button) { font = font };
            EditorGUILayout.LabelField("무제한 연출 테스트 · 전투 저장과 체력 변화 없음", text);
            if (failed)
            {
                EditorGUILayout.HelpBox("석굴 미리보기를 열지 못했습니다. Unity Console을 확인하세요.", MessageType.Error);
                return;
            }
            double now = EditorApplication.timeSinceStartup;
            bool playing = preview?.IsPlaying(now) ?? false;
            using (new EditorGUI.DisabledScope(playing))
                adventurerSword = EditorGUILayout.ToggleLeft("금발 모험가 · 검 휘두르기", adventurerSword);
            guardSkin = EditorGUILayout.ToggleLeft("PixelLab 갑옷 기사 외형", guardSkin);
            using var view = new EditorGUILayout.ScrollViewScope(scroll);
            scroll = view.scrollPosition;
            var area = GUILayoutUtility.GetAspectRect(16f / 9f, GUILayout.ExpandWidth(true));
            if (Event.current.type == EventType.Repaint)
            {
                try
                {
                    preview ??= new Dungeon2DPreview();
                    GUI.DrawTexture(area, preview.Render(now, 1, 1, guardSkin, adventurerSword),
                        ScaleMode.ScaleToFit, false);
                }
                catch (Exception failure) when (failure is IOException or InvalidOperationException or UnityException)
                {
                    Debug.LogException(failure);
                    DisposePreview();
                    failed = true;
                    Repaint();
                }
            }

            EditorGUILayout.LabelField(playing ? currentAction + " · 재생 중" :
                "재생할 공격이나 스킬을 선택하세요.", text);
            using (new EditorGUI.DisabledScope(playing || preview == null))
            {
                if (adventurerSword)
                {
                    DrawAction(0, now, button);
                    return;
                }
                for (int i = 0; i < Actions.Length; i += 2)
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        DrawAction(i, now, button);
                        DrawAction(i + 1, now, button);
                    }
                if (GUILayout.Button("경비병 반격 · 아군 피격", button))
                    PlayReply(now);
            }
        }

        void DrawAction(int index, double now, GUIStyle button)
        {
            if (GUILayout.Button(Actions[index].label, button))
                PlayAction(index, now);
        }

        void PlayAction(int index, double now)
        {
            var (label, effect, cast) = Actions[index];
            currentAction = label;
            preview.PlayAction(now, true, effect, cast, 1, 1);
            Repaint();
        }

        void PlayReply(double now)
        {
            currentAction = "경비병 반격";
            preview.PlayAction(now, false, "", false, 1, 1);
            Repaint();
        }

        void OnDisable()
        {
            EditorApplication.update -= RepaintWhilePlaying;
            DisposePreview();
            if (font != null)
                DestroyImmediate(font);
        }

        void DisposePreview()
        {
            preview?.Dispose();
            preview = null;
        }
    }
}
