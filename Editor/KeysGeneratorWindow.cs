using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;
using System;

namespace LocalCouponer.EditorUtility
{
    public class KeysGeneratorWindow : EditorWindow, IHasCustomMenu
    {
        bool areKeysGenerated;
        string publicKey;
        string privateKey;
        bool isPrivateKeyCopied;
        bool isPublicKeyCopied;
        bool isPublicKeyEmbedded;
        static Color colorGreen = new(.66f, 1f, .66f);
        static Color colorYellow = new(.95f, .95f, .22f);

        [MenuItem("Tools/LocalCouponer/Keys Generator")]
        public static void ShowWindow()
        {
            var window = GetWindow<KeysGeneratorWindow>("Keys Generator");
            window.titleContent = new("Keys Generator");
            window.minSize = new Vector2(400, 300);
        }

        public void AddItemsToMenu(GenericMenu menu)
        {
            menu.AddItem(new GUIContent("Reset"), false, Reset);
        }

        public void CreateGUI()
        {
            var root = rootVisualElement;
            root.Clear();

            root.Add(CreateGenerateButton(
                areKeysGenerated, 
                () => GenerateButton_ClickEvent(ref areKeysGenerated)));

            if (string.IsNullOrEmpty(publicKey))
                return;

            root.Add(CreatePrivateKeyField(privateKey));
            root.Add(CreateCopyPrivateKeyButton(CopyPrivateKeyButton_ClickEvent, isPrivateKeyCopied));
            root.Add(CreateSeparator());
            root.Add(CreatePublicKeyField(publicKey));
            root.Add(CreateCopyPublicKeyButton(CopyPublicKeyButton_ClickEvent, isPublicKeyCopied));
            root.Add(CreateEmbedPublicKeyButton(EmbedPublicKeyButton_ClickEvent, isPublicKeyEmbedded));
        }

        #region [Methods: Create UIs]

        static Button CreateGenerateButton(bool areKeysGenerated, Action clickEvent)
        {
            return new(clickEvent)
            {
                text = "Generate Keys",
                style =
                {
                    minHeight = EditorGUIUtility.singleLineHeight * 2,
                    opacity = areKeysGenerated ? .5f : 1f,
                }
            };
        }
        static TextField CreatePrivateKeyField(string value)
        {
            return new("Private Key")
            {
                value = value,
                multiline = true,
                isReadOnly = true,
                style =
                {
                    minHeight = EditorGUIUtility.singleLineHeight * 2,
                    maxHeight = EditorGUIUtility.singleLineHeight * 4,
                    whiteSpace = WhiteSpace.Normal,
                },
            };
        }

        static Button CreateCopyPrivateKeyButton(Action clickEvent, bool isCopied)
        {
            var button = new Button(clickEvent)
            {
                text = isCopied 
                    ? $"Private Key Copied! Store it securely. {DateTime.Now:HH:mm:ss}" 
                    : "Copy Private Key"
            };
            if (isCopied)
                button.style.color = colorYellow;
            return button;
        }

        static TextField CreatePublicKeyField(string value)
        {
            return new("Public Key")
            {
                value = value,
                multiline = true,
                isReadOnly = true,
                style =
                {
                    minHeight = EditorGUIUtility.singleLineHeight * 2,
                    maxHeight = EditorGUIUtility.singleLineHeight * 4,
                    whiteSpace = WhiteSpace.Normal,
                },
            };
        }

        static Button CreateCopyPublicKeyButton(Action clickEvent, bool isCopied)
        {
            var button = new Button(clickEvent)
            {
                text = isCopied 
                    ? $"Public Key Copied! {DateTime.Now:HH:mm:ss}" 
                    : "Copy Public Key"
            };
            if (isCopied)
                button.style.color = colorGreen;
            return button;
        }

        static Button CreateEmbedPublicKeyButton(Action clickEvent, bool isEmbedded)
        {
            var button = new Button(clickEvent)
            {
                text = isEmbedded 
                    ? $"Public Key Embedded! {DateTime.Now:HH:mm:ss}" 
                    : "Embed to CouponGeneratorWindow.cs (for testing)",
                style =
                {
                    minHeight = EditorGUIUtility.singleLineHeight * 2,
                }
            };
            if (isEmbedded)
                button.style.color = colorGreen;
            return button;
        }

        static VisualElement CreateSeparator()
        {
            return new()
            {
                style = 
                {
                    height = 2,
                    marginTop = 10,
                    marginBottom = 10,
                    backgroundColor = Color.gray3,
                }
            };
        }

        #endregion

        #region [Methods: Main Logic]

        void Reset()
        {
            areKeysGenerated = false;
            publicKey = string.Empty;
            privateKey = string.Empty;
            isPrivateKeyCopied = false;
            isPublicKeyCopied = false;
            isPublicKeyEmbedded = false;
            CreateGUI();
        }

        void GenerateButton_ClickEvent(ref bool areKeysGenerated)
        {
            try
            {
                (privateKey, publicKey) = KeysGenerator.Generate();
                EditorGUIUtility.systemCopyBuffer = privateKey;
                areKeysGenerated = true;
                isPrivateKeyCopied = true;
                isPublicKeyCopied = false;
                isPublicKeyEmbedded = false;
                CreateGUI();
            }
            catch (Exception ex)
            {
                Debug.LogError($"Error generating keys: {ex.Message}");
            }
        }

        void CopyPrivateKeyButton_ClickEvent()
        {
            EditorGUIUtility.systemCopyBuffer = privateKey;
            isPrivateKeyCopied = true;
            CreateGUI();
        }

        void CopyPublicKeyButton_ClickEvent()
        {
            EditorGUIUtility.systemCopyBuffer = publicKey;
            isPublicKeyCopied = true;
            CreateGUI();
        }

        void EmbedPublicKeyButton_ClickEvent()
        {
            try
            {
                if (!TryGetCouponGeneratorWindowFilePath(out var filePath))
                    throw new Exception("CouponGeneratorWindow.cs file not found in Assets or Packages folder.");

                KeysGenerator.EmbedPublicKey(publicKey, filePath);
                AssetDatabase.Refresh();
                isPublicKeyEmbedded = true;
                CreateGUI();
                Debug.Log("Public key embedded to CouponGeneratorWindow.cs successfully.");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Error embedding public key: {ex.Message}");
            }
        }
        
        static bool TryGetCouponGeneratorWindowFilePath(out string filePath)
        {
            var assetPath = "Assets/LocalCouponer/Editor/CouponGeneratorWindow.cs";
            if (System.IO.File.Exists(assetPath))
            {
                filePath = assetPath;
                return true;
            }

            var packagePath = "Packages/com.rayofideas.localcouponer/Editor/CouponGeneratorWindow.cs";
            if (System.IO.File.Exists(packagePath))
            {
                filePath = packagePath;
                return true;
            }

            filePath = null;
            return false;
        }

        #endregion
    }
}