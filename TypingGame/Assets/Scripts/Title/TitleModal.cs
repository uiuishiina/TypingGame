using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;
using UnityEngine.UI;


namespace KTC.Title
{
    using TweenCore = TweenerCore<Vector3, Vector3, VectorOptions>;
    public class TitleModal : MonoBehaviour
    {
        /// <summary>
        /// 拡大方向指定Enum
        /// </summary>
        enum OpenFlag
        {
            width,
            height
        }

        /// <summary>
        /// 拡大方向指定変数
        /// </summary>
        [SerializeField] OpenFlag _openFlag = OpenFlag.width;

        /// <summary>
        /// アニメーション対象のボーダーイメージ
        /// </summary>
        [SerializeField] Image _borderImage = null;

        /// <summary>
        /// 子オブジェクト参照配列
        /// </summary>
        Transform[] childrenList = null;

        private void Awake()
        {
            if(_borderImage == null)
            {
                Debug.LogError($"TitleModal BorderImage Not Set : ObjName = {this.gameObject.name}");
                return;
            }

            //  ボーダー初期化
            SetBorderRect(_borderImage.rectTransform, 0);

            //  ボーダー参照指定から外すため -1 
            childrenList = new Transform[transform.childCount - 1];

            int index = 0;

            // 子オブジェクト全取得
            foreach (Transform child in transform)
            {
                if (child == _borderImage.gameObject.transform)
                {
                    continue;
                }
                childrenList[index] = child;
                ++index;
            }

            SetActiveChildren(childrenList, false);
        }

        /// <summary>
        /// 拡大アニメーション実行関数
        /// </summary>
        public void OpenAnimation(Action callback = null)
        {
            ExpansionBorderRect(_borderImage.rectTransform, 1, () =>
            {
                SetActiveChildren(childrenList, true);
                if(callback != null)
                {
                    callback();
                }
            });
        }

        /// <summary>
        /// 縮小アニメーション実行関数
        /// </summary>
        public void CloseAnimation(Action callback = null)
        {
            SetActiveChildren(childrenList, false);
            ExpansionBorderRect(_borderImage.rectTransform, 0, () => 
            {
                if (callback != null)
                {
                    callback();
                }
            });
        }

        /// <summary>
        /// 子オブジェクト Active 全セット関数
        /// </summary>
        /// <param name="children">子オブジェクトリスト</param>
        /// <param name="activeFlag">セットするActiveFlag</param>
        void SetActiveChildren(Transform[] children,bool activeFlag)
        {
            foreach(Transform transform in children)
            {
                transform.gameObject.SetActive(activeFlag);
            }
        }

        /// <summary>
        /// ボーダー初期化関数
        /// </summary>
        /// <param name="rect">初期化するボーダーのトランスフォーム</param>
        /// <param name="scaleValue">初期化する拡大率</param>
        void SetBorderRect(RectTransform rect,float scaleValue)
        {
            if (_openFlag == OpenFlag.width)
            {
                TitleUIAnimation.InitializeRectX(rect, scaleValue).Play();
            }
            else
            {
                TitleUIAnimation.InitializeRectY(rect, scaleValue).Play();
            }
        }

        /// <summary>
        /// ボーダー拡大,縮小関数
        /// </summary>
        /// <param name="rect">変化するボーダーのトランスフォーム</param>
        /// <param name="scaleValue">最終的な拡大率</param>
        /// <param name="callBack">終了時CallBack</param>
        void ExpansionBorderRect(RectTransform rect, float scaleValue, TweenCallback  callBack = null)
        {
            if (_openFlag == OpenFlag.width)
            {
                TitleUIAnimation.ExpansionRectX(rect, callBack, scaleValue).Play();
            }
            else
            {
                TitleUIAnimation.ExpansionRectY(rect, callBack, scaleValue).Play();
            }
        }
    }
}