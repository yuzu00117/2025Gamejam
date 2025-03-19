using System.Collections.Generic;
using UnityEngine;

public class UISwapMainHand : MonoBehaviour
{
    [SerializeField] private PlayerStatus playerStatus;
    [SerializeField] private List<UIAbilityInfo> abilityInfos;

    private UIAbilityInfo mainHandAbilityInfo;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // メインハンドのアビリティ情報を取得
        foreach (UIAbilityInfo abilityInfo in abilityInfos) {
            if(abilityInfo.transform.parent.name == "Main") {
                mainHandAbilityInfo = abilityInfo;
                break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        PlayerStatus.Ability mainHandAbility = mainHandAbilityInfo.GetAbility();
        PlayerStatus.Ability playerAbility = playerStatus.GetAbility();

        // 今のプレイヤーのアビリティとメインハンドのアビリティが違う場合UIの方でスワップする
        if (mainHandAbility != playerAbility) {
            foreach (UIAbilityInfo abilityInfo in abilityInfos) {
                if (abilityInfo.GetAbility() == playerAbility) {
                    Transform mainHand = mainHandAbilityInfo.transform.parent;
                    Transform subHand = abilityInfo.transform.parent;

                    UIAbilityInfo mainInfo = mainHandAbilityInfo;
                    UIAbilityInfo subInfo = abilityInfo;

                    abilityInfo.transform.SetParent(null);
                    mainInfo.transform.SetParent(null);

                    // 座標を入れ替える
                    mainInfo.transform.position = subHand.position;
                    subInfo.transform.position = mainHand.position;

                    // スケールを入れ替える
                    mainInfo.transform.localScale = subHand.localScale;
                    subInfo.transform.localScale = mainHand.localScale;

                    abilityInfo.transform.SetParent(mainHand);
                    mainHandAbilityInfo.transform.SetParent(subHand);

                    mainHandAbilityInfo = abilityInfo;
                    break;
                }
            }
        }
    }
}
