using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharacterH1 : interactive
{
    private DialogueControlerH1 dialogueControlerH1;

    public ItemName GiveYouItem;

    private void Awake()
    {
        dialogueControlerH1 = GetComponent<DialogueControlerH1>();
    }

    public ItemName wrongitemName1;
    public ItemName wrongitemName2;

    public override void CheckItem(ItemName itemName)
    {
        if (dialogueControlerH1.isWrong1)//
        {
            dialogueControlerH1.ShowDialogueWrong1();
            return;
        }

        if (dialogueControlerH1.isWrong2)//
        {
            dialogueControlerH1.ShowDialogueWrong2();
            return;
        }


        if (dialogueControlerH1.isFirst)
        {
            if(itemName == requireItem)
            {
                //你怎么知道我想喝温水
                //Z：您好，我好像把钱包弄丢了，里面有我的船票和其他物品。您能够帮我寻找一下吗？
                //下面有服务台规则。去控制室找船长去，别找我。
                //F1

                dialogueControlerH1.ShowDialogueF1();
                EventHandler.CallItemUseEvent(itemName);

            }
            else
            {
                //Z：您好，我好像把钱包弄丢了，里面有我的船票和其他物品。您能够帮我寻找一下吗？
                //女人：先帮我接个水去。等会再说
                //F2
                dialogueControlerH1.ShowDialogueF2();
            }
        }
        else
        {
            if (itemName == requireItem && !isDone)
            {
                isDone = true;
                //使用物品，移除物品

                //女人：还是温水适合我。
                //Z：所以我的船票有什么办法吗?
                //女人：自己看，下面有服务台规则。去控制室找船长去，别找我。
                OnClickedAction();

                EventHandler.CallItemUseEvent(itemName);

            }
            else if (itemName == requireItem && isDone)
            {
                //去控制室找船长去，别找我。
                //F3
                dialogueControlerH1.ShowDialogueF3();
            }
            else if (itemName == wrongitemName1 && !isDone)
            {
                //女人：我不要这个冷水！换一个！
                //女人把水泼到了地上

                dialogueControlerH1.ShowDialogueWrong1();
                EventHandler.CallItemUseEvent(itemName);
                InventoryManager.Instance.AddItemName(GiveYouItem);


            }
            else if (itemName == wrongitemName2 && !isDone)
            {
                //女人：我不要这个热水！换一个！
                //女人把水泼到了地上

                dialogueControlerH1.ShowDialogueWrong2();
                EventHandler.CallItemUseEvent(itemName);
                InventoryManager.Instance.AddItemName(GiveYouItem);
            }
            else//其他物品
            {
                if(isDone == true)
                {
                    //去控制室找船长去，别找我。
                    //F3
                    dialogueControlerH1.ShowDialogueF3();
                }
                else
                {
                    //怎么还不去帮我接水。快点去。
                    //F4
                    dialogueControlerH1.ShowDialogueF4();
                }
            }
        }
        
    }

    public override void EmptyClicked()
    {
        if (dialogueControlerH1.isWrong1)
        {
            dialogueControlerH1.ShowDialogueWrong1();
            return;
        }

        if (dialogueControlerH1.isWrong2)
        {
            dialogueControlerH1.ShowDialogueWrong2();
            return;
        }


        if (dialogueControlerH1.isFirst)
        {
            
            //Z：您好，我好像把钱包弄丢了，里面有我的船票和其他物品。您能够帮我寻找一下吗？
            //女人：先帮我接个水去。等会再说
            //F2

            dialogueControlerH1.ShowDialogueF2();
        }
        else
        {
            if (isDone)
            {

                dialogueControlerH1.ShowDialogueFinish();
            }
            else
            {
                //怎么还不去帮我接水。快点去。
                //F4
                dialogueControlerH1.ShowDialogueF4();
            }
        }
        
        //对话内容B
    }

    protected override void OnClickedAction()
    {
        //对话内容A使用了正确的道具

        dialogueControlerH1.ShowDialogueFinish();
    }
}
