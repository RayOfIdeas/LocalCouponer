using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;
using System;

namespace LocalCouponer.EditorUtility
{
    public class CouponGeneratorWindow : EditorWindow, IHasCustomMenu
    {
        const string VERIFIER_CODE = "";
        enum VerifyResult { None, Success, Failed }
        string privateKey;
        string data;
        string coupon;
        string publicKey = VERIFIER_CODE;
        string couponToVerify;
        string dataToVerify;
        VerifyResult verifyResult;
        bool isCouponGeneratorExpanded = true;
        bool isCouponVerifierExpanded = true;
        bool isCouponGenerated;
        bool isCouponCopied;
        static Color colorRed = new(1f, .66f, .66f);
        static Color colorGreen = new(.66f, 1f, .66f);

        [MenuItem("Tools/LocalCouponer/Coupon Generator")]
        public static void ShowWindow()
        {
            var window = GetWindow<CouponGeneratorWindow>("Coupon Generator");
            window.titleContent = new("Coupon");
            window.minSize = new Vector2(400, 300);
        }

        public void AddItemsToMenu(GenericMenu menu)
        {
            menu.AddItem(new GUIContent("Reset"), false, Reset);
        }

        public void CreateGUI()
        {
            var root = rootVisualElement;
            rootVisualElement.Clear();
            CreateCouponGeneratorSegment(root);
            CreateCouponVerifierSegment(root);
        }

        void CreateCouponGeneratorSegment(VisualElement root)
        {
            root.Add(CreateCouponGeneratorFoldout(isCouponGeneratorExpanded, evt => { isCouponGeneratorExpanded = evt.newValue; CreateGUI(); }));
            if (!isCouponGeneratorExpanded)
                return;
            root.Add(CreatePrivateKeyField(privateKey, evt => privateKey = evt.newValue));
            root.Add(CreateDataField(data, evt => data = evt.newValue));
            root.Add(CreateGenerateButton(GenerateButton_ClickEvent, isCouponGenerated));
            if (!string.IsNullOrEmpty(coupon))
            {
                root.Add(CreateCouponTextField(coupon));
                root.Add(CreateCopyCouponButton(CopyCouponButton_ClickEvent, isCouponCopied));
            }
        }

        void CreateCouponVerifierSegment(VisualElement root)
        {
            root.Add(CreateCouponVerifierFoldout(isCouponVerifierExpanded, evt => { isCouponVerifierExpanded = evt.newValue; CreateGUI(); }));
            if (!isCouponVerifierExpanded)
                return;
            root.Add(CreatePublicKeyField(publicKey, evt => publicKey = evt.newValue));
            root.Add(CreateCouponToVerifyTextField(couponToVerify, evt => couponToVerify = evt.newValue));
            root.Add(CreateDataToVerifyField(dataToVerify, evt => dataToVerify = evt.newValue));
            root.Add(CreateVerifyCouponButton(VerifyCouponButton_ClickEvent, verifyResult));
        }

        #region [Methods: Coupon Generator UIs]

        static Foldout CreateCouponGeneratorFoldout(bool isExpanded, EventCallback<ChangeEvent<bool>> callback)
        {
            var foldout = new Foldout
            {
                text = "Coupon Generator",
                value = isExpanded,
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    fontSize = 12,
                    marginTop = 5,
                    marginBottom = 5,
                }
            };
            foldout.RegisterValueChangedCallback(callback);
            return foldout;
        }

        static TextField CreatePrivateKeyField(string value, EventCallback<ChangeEvent<string>> callback)
        {
            var textField = new TextField("Private Key")
            {
                value = value,
            };
            textField.RegisterValueChangedCallback(callback);
            return textField;
        }

        static TextField CreateDataField(string value, EventCallback<ChangeEvent<string>> callback)
        {
            var textField = new TextField("Data", -1, true, false, '\0')
            {
                value = value,
                style =
                {
                    maxHeight = EditorGUIUtility.singleLineHeight * 8,
                }
            };
            textField.RegisterValueChangedCallback(callback);
            return textField;
        }
        
        static Button CreateGenerateButton(Action clickEvent, bool isGenerated)
        {
            var button = new Button(clickEvent)
            {
                text = isGenerated 
                    ? $"Coupon Generated! {DateTime.Now:HH:mm:ss}" 
                    : "Generate",
                style =
                {
                    minHeight = EditorGUIUtility.singleLineHeight * 2,
                }
            };
            if (isGenerated)
                button.style.color = colorGreen;
            return button;
        }

        static TextField CreateCouponTextField(string value)
        {
            return new(value)
            {
                label = "Coupon",
                value = value,
                multiline = true,
                isReadOnly = true,
                style =
                {
                    whiteSpace = WhiteSpace.Normal,
                },
            };
        }

        static Button CreateCopyCouponButton(Action clickEvent, bool isCopied)
        {
            var button = new Button(clickEvent)
            {
                text = isCopied 
                    ? $"Coupon Copied! {DateTime.Now:HH:mm:ss}" 
                    : "Copy Coupon"
            };
            if (isCopied)
                button.style.color = colorGreen;
            return button;
        }
        
        #endregion

        #region [Methods: Coupon Verifier UIs]

        static Foldout CreateCouponVerifierFoldout(bool isExpanded, EventCallback<ChangeEvent<bool>> callback)
        {
            var foldout = new Foldout
            {
                text = "Coupon Verifier",
                value = isExpanded,
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    fontSize = 12,
                    marginTop = 10,
                    marginBottom = 5,
                }
            };
            foldout.RegisterValueChangedCallback(callback);
            return foldout;
        }

        static TextField CreatePublicKeyField(string value, EventCallback<ChangeEvent<string>> callback)
        {
            var textField = new TextField("Public Key")
            {
                value = value,
            };
            textField.RegisterValueChangedCallback(callback);
            return textField;
        }

        static TextField CreateCouponToVerifyTextField(string couponToVerify, EventCallback<ChangeEvent<string>> callback)
        {
            var textField = new TextField("Coupon to Verify")
            {
                value = couponToVerify,
                multiline = true,
                style =
                {
                    maxHeight = EditorGUIUtility.singleLineHeight * 8,
                },
            };
            textField.RegisterValueChangedCallback(callback);
            return textField;
        }

        static TextField CreateDataToVerifyField(string dataToVerify, EventCallback<ChangeEvent<string>> callback)
        {
            var textField = new TextField("Data to Verify")
            {
                value = dataToVerify,
                multiline = true,
                style =
                {
                    maxHeight = EditorGUIUtility.singleLineHeight * 8,
                }
            };
            textField.RegisterValueChangedCallback(callback);
            return textField;
        }

        static Button CreateVerifyCouponButton(Action clickEvent, VerifyResult result)
        {
            var button = new Button(clickEvent)
            {
                text = result switch
                {
                    VerifyResult.Success => $"Verification Succeeded! {DateTime.Now:HH:mm:ss}",
                    VerifyResult.Failed => $"Verification Failed. {DateTime.Now:HH:mm:ss}",
                    _ => "Verify Coupon"
                }
            };
            if (result == VerifyResult.Success)
                button.style.color = colorGreen;
            else if (result == VerifyResult.Failed)
                button.style.color = colorRed;
            return button;
        }

        #endregion
        
        #region [Methods: Main Logic]

        void Reset()
        {
            privateKey = string.Empty;
            data = string.Empty;
            coupon = string.Empty;
            publicKey = VERIFIER_CODE;
            couponToVerify = string.Empty;
            dataToVerify = string.Empty;
            verifyResult = VerifyResult.None;
            isCouponGeneratorExpanded = true;
            isCouponVerifierExpanded = true;
            isCouponGenerated = false;
            isCouponCopied = false;
            CreateGUI();
        }
            
        void GenerateButton_ClickEvent()
        {
            try
            {
                coupon = CouponGenerator.Generate(data, privateKey);
                EditorGUIUtility.systemCopyBuffer = coupon;
                isCouponGenerated = true;
                isCouponCopied = false;
                CreateGUI();
            }
            catch (Exception ex)
            {
                Debug.LogError($"Error generating coupon: {ex.Message}");
            }       
        }

        void CopyCouponButton_ClickEvent()
        {
            EditorGUIUtility.systemCopyBuffer = coupon;
            isCouponCopied = true;
            CreateGUI();
        }

        void VerifyCouponButton_ClickEvent()
        {
            var result = Verifier.Verify(couponToVerify, dataToVerify, publicKey);
            verifyResult = result ? VerifyResult.Success : VerifyResult.Failed;
            CreateGUI();
        }

        #endregion
    }
}
