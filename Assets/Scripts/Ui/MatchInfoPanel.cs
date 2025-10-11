using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Match3.Core;

namespace Match3.UI
{
    public class MatchInfoPanel : MonoBehaviour
    {
        [Header("UI References")]
        public Transform panelContainer;
        public GameObject matchInfoPrefab;
        
        [Header("Rune Type Icons")]
        public Sprite attackIcon;
        public Sprite critIcon;
        public Sprite healIcon;
        public Sprite defenceIcon;
        public Sprite manaIcon;
        public Sprite expIcon;
        
        private Dictionary<RuneType, MatchInfoItemTemplate> activeItems = new Dictionary<RuneType, MatchInfoItemTemplate>();
        
        public void AddMatchInfo(RuneType runeType, float score)
        {
            if (activeItems.ContainsKey(runeType))
            {
                // Cập nhật giá trị hiện có
                activeItems[runeType].AddScore(score);
            }
            else
            {
                // Tạo item mới
                CreateMatchInfoItem(runeType, score);
            }
        }
        
        public void RemoveMatchInfo(RuneType runeType, float amount)
        {
            if (activeItems.ContainsKey(runeType))
            {
                activeItems[runeType].RemoveScore(amount);
                
                // Nếu score <= 0 thì xóa item
                if (activeItems[runeType].GetScore() <= 0)
                {
                    Destroy(activeItems[runeType].gameObject);
                    activeItems.Remove(runeType);
                }
            }
        }
        
        public void ClearAll()
        {
            foreach (var item in activeItems.Values)
            {
                if (item != null)
                    Destroy(item.gameObject);
            }
            activeItems.Clear();
        }
        
        private void CreateMatchInfoItem(RuneType runeType, float score)
        {
            GameObject itemObj = Instantiate(matchInfoPrefab, panelContainer);
            MatchInfoItemTemplate item = itemObj.GetComponent<MatchInfoItemTemplate>();
            
            if (item == null)
                item = itemObj.AddComponent<MatchInfoItemTemplate>();
            
            // Initialize thông tin
            item.Initialize(runeType, GetRuneIcon(runeType), score);
            activeItems[runeType] = item;
        }
        
        private Sprite GetRuneIcon(RuneType runeType)
        {
            switch (runeType)
            {
                case RuneType.Attack: return attackIcon;
                case RuneType.Crit: return critIcon;
                case RuneType.Heal: return healIcon;
                case RuneType.Defence: return defenceIcon;
                case RuneType.Mana: return manaIcon;
                case RuneType.Exp: return expIcon;
                default: return attackIcon;
            }
        }
    }
}
