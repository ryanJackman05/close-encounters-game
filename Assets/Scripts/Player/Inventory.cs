using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Button = UnityEngine.UIElements.Button;

public class Inventory : MonoBehaviour
{
    // consts
    private static readonly Vector3 ITEM_OPTIONS_MENU_OFFSET = new Vector3(-60,0);
    private LayerMask mask;
    
    public bool isOpen, setOpen; // setOpen: waiter boolean that marks the status for Update to begin opening. setOpen will always be false/true before isOpen, and a stable pause state is when both are equal
    private InventoryItem selectedItem = null;
    
    public InventoryItem[] items = new InventoryItem[8];
    public InventoryItem equippedItem = null;
    public Weapon equippedWeapon = null;
    GameObject firstSlotGameObject = null;
    Image[] images; // references to the image component of each itemSlot
    public Image equippedItemImage; // Image component of the top item slot

    public GameObject itemsPanel, inventoryScreen, itemSlotPrefab;
    public Transform equippedItemAnchor;

    [Header("Menus and Selection")]
    public GameObject itemOptionsPanel;
    public UI_DropItemPanel dropItemPanel;
    public UI_ExamineView examineView;
    public RectTransform selectionPointer;
    public Sprite empty;

    public GameObject examineItem;

    public GameObject itemViewer; // box for examining items; DontDestoryOnLoad
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(itemViewer);
        DontDestroyOnLoad(selectionPointer.root.gameObject);
        mask = LayerMask.GetMask("Interact");
        images = new Image[8];
        for (int i = 0; i < items.Length; i++)
        {
            GameObject slot = Instantiate(itemSlotPrefab, itemsPanel.transform);
            if(i==0) firstSlotGameObject = slot;
            images[i] = slot.GetComponent<Image>();
            int x = i%2==0?-22:22;
            int y = 66 - (i/2*44);
            slot.GetComponent<RectTransform>().anchoredPosition = new Vector3(x, y, 0);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isOpen)
        {
            if (EventSystem.current.currentSelectedGameObject != null)
            {
                examineView.ClearText();
                if (EventSystem.current.currentSelectedGameObject.GetComponent<UI_ItemSlot>() is var slot && slot != null)
                {
                    for (int i = 0; i < images.Length; i++)
                    {
                        if (images[i] == slot.itemImage && items[i].item != null)
                        { // same Image component. Get item info and change options
                            examineView.SetText(items[i].item.name); // i should correlate between images and items
                            break;
                        }
                    }
                }
                
                selectionPointer.position = EventSystem.current.currentSelectedGameObject.transform.position;
            }
        }
        
        // TODO OPTIMIZE
        if (setOpen /*!= isOpen*/)
        {
            // wait until faded
            if (!isOpen && Blackout.Instance.isBlack())
            {
                isOpen = true;
                inventoryScreen.SetActive(true);
                Blackout.Instance.FadeIn();
                EventSystem.current.SetSelectedGameObject(firstSlotGameObject);
            }
        }
        else
        {
            if (isOpen && Blackout.Instance.isBlack())
            {
                isOpen = false;
                inventoryScreen.SetActive(false);
                Blackout.Instance.FadeIn();
                GameManager.instance.SetPause(false);
            }
        }
    }

    // ###############################
    // INPUT HANDLERS
    // ###############################
    void OnInventory() // when inventory key pressed
    {
        if (selectedItem != null && 
            (itemOptionsPanel.activeInHierarchy 
             || dropItemPanel.gameObject.activeInHierarchy 
             || examineView.gameObject.activeInHierarchy)) // if any menus currently open
        { // in menu context. Back out to main inventory
            CloseDropItemPanel();
            CloseExamineView();
            selectedItem = null;
        }
        else if (isOpen)
        { // not in any context, close inventory
            ToggleInventory();
        }
    }
    void OnNavigate()
    {
        if (EventSystem.current.currentSelectedGameObject != null)
        {
            print(EventSystem.current.currentSelectedGameObject.name);
        }
    }
    
    // ###############################
    // STATE & MENU CHANGES
    // ###############################
    public void ToggleInventory()
    {
        if (!isOpen)
        {
            GameManager.instance.SetPause(true);
            Blackout.Instance.FadeOut();
            setOpen = true;
        }
        else
        {// check if not in prompt, or menu open. Only close fully if no popups
            if ( /*Not in menu*/true)
            {
                Blackout.Instance.FadeOut();
                setOpen = false;
            }
        }
    }
    
    public void OpenItemOptionsPanel(Image itemSlot) // open item options panel at itemslot position
    {
        selectedItem = null;
        // get relevant Item Panel
        for (int i = 0; i < images.Length; i++)
        {
            if (images[i] == itemSlot)
            { // same Image component. Get item info and change options
                selectedItem = items[i]; // i should correlate between images and items
                break;
            }
        }
        if (selectedItem == null || selectedItem.item == null) // make sure selected item slot has item
        {
            selectedItem = null; // for safety
            return; 
        }
        SetUpOptionsPanel(selectedItem); // change options
        itemOptionsPanel.SetActive(true);
        itemOptionsPanel.transform.position = itemSlot.transform.position + ITEM_OPTIONS_MENU_OFFSET;
    }
    public void CloseItemOptionsPanel()
    {
        EventSystem.current.SetSelectedGameObject(firstSlotGameObject);
        itemOptionsPanel.SetActive(false);
    }
    void SetUpOptionsPanel(InventoryItem invItem) // rewrite the options panel's buttons to fit invItem.item's useCases
    {
        UI_ItemOption[] options = itemOptionsPanel.GetComponentsInChildren<UI_ItemOption>();
        for (int uc = 0; uc < invItem.item.useCases.Length; uc++)
        { // foreach useCase
            // place & update a button
            if (invItem.item.useCases[uc] == Item.UseCase.Equip && equippedItem == invItem)
            {// if the next button is equip, but the current item is already equipped
                options[uc].SetOption(Item.UseCase.Unequip, uc); // set button to unequip
                continue;
            }
            // otherwise as normal
            options[uc].SetOption(invItem.item.useCases[uc], uc);
        }
        EventSystem.current.SetSelectedGameObject(options[0].gameObject);
    }

    void OpenExamineView()
    {
        examineView.Open(selectedItem.item);
        if (selectedItem.item.model != null)
        {
            examineItem.GetComponent<MeshFilter>().mesh = selectedItem.item.model;
            examineItem.GetComponent<MeshRenderer>().material = selectedItem.item.material;
        }
        else
        {
            examineItem.GetComponent<MeshFilter>().mesh = null;
            GameObject g = Instantiate(selectedItem.item.modelPrefab, examineItem.transform);
            foreach (Transform child in g.transform)
            {
                child.gameObject.layer = LayerMask.NameToLayer("Item"); // set the item to be viewable by the item cam
                foreach (Transform child2 in child) // try another layer lower
                {
                    child2.gameObject.layer = LayerMask.NameToLayer("Item");
                }
            }
        }
        examineItem.GetComponent<Animation>().Play("examine_PopUp");
    }
    void CloseExamineView() // back out of examine view and reset 
    {
        examineView.ClearText();
        examineItem.GetComponent<MeshFilter>().mesh = null;
        examineItem.GetComponent<MeshRenderer>().material = null;
        EventSystem.current.SetSelectedGameObject(firstSlotGameObject);
    }
    
    // #### OpenDropItemPanel() does not exist, handled by UI_DropItemPanel.cs
    public void CloseDropItemPanel()
    {
        //EventSystem.current.SetSelectedGameObject(firstSlotGameObject); called by CloseItemOptionsPanel
        CloseItemOptionsPanel();
        dropItemPanel.gameObject.SetActive(false);
    }
    
    // ###############################
    // ACTIONS & UPDATES
    // ###############################
    public /*async Task<bool>*/bool AddItem(PickupItem pickup)
    {
        for(int i=0;i<items.Length;i++) // check all item slots
        {
            if (items[i].item == null) // if empty
            {
                int leftOver = pickup.amount - pickup.item.maxAmount;
                if (leftOver > 0) pickup.amount = leftOver;
                else Destroy(pickup.gameObject); // there is no item left on floor
                items[i] = new InventoryItem(pickup);
                UpdateIcons();
                return true;
            }
            // if not same item
            if (items[i].item.name != pickup.item.name || !items[i].item.stackable) continue; // continue to next slot
            int returnAmount = items[i].AddAmount(pickup.amount);
            print(returnAmount);
            if (returnAmount == -1)
            {
                return false;
            }
            if (returnAmount > 0)
            {
                /*Put back on floor*/;
                GameManager.instance.SetEventText("Left "+returnAmount+' '+pickup.item.name+'.');
                pickup.amount = returnAmount;
                UpdateIcons();
                return true;
            }
            // returnAmount must be 0
            Destroy(pickup.gameObject);
            UpdateIcons();
            return true;
        }
        GameManager.instance.SetEventText("Not enough room to hold this.");
        return false;
    }
    public void DropSelectedItem() // todo improve selectedItem with index
    {
        for(int i=0;i<items.Length;i++) // check all item slots
        {
            if (items[i] == selectedItem) // if empty
            {
                items[i] = new InventoryItem();
                print("dropped");
                break;
            }
        }
        // collapse menus
        CloseDropItemPanel();
        CloseItemOptionsPanel();
        CloseExamineView();
        UpdateIcons();
    }
    public void UseOption() // called by itemOption. "Uses" the currently selected item
    {
        Collider[] interactColliders = Physics.OverlapBox(transform.position + transform.forward*.5f, new Vector3(.5f, 1, .5f), transform.rotation, mask);
        if (interactColliders.Length > 0) // todo interact priority yes or no??
        {
            bool worked = false;
            if (interactColliders[0].gameObject.GetComponent<Interactable>() != null)
            {
                worked = interactColliders[0].gameObject.GetComponent<Interactable>().Interact(selectedItem.item);
                print(worked ? "Activated" : "That didn't work");
            }

            if (worked)
            {
                DropSelectedItem();
                CloseItemOptionsPanel();
                ToggleInventory();
            }
            else
            {
                examineView.SetText("That didn't work.");
            }
        }
        
    }
    public void UpdateIcons() // set all images to the image reference within each Item scriptableObject
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i].item is var invItem && invItem != null)
            {
                images[i].sprite = invItem.iconSprite;
            }
            else
            {
                images[i].sprite = itemSlotPrefab.GetComponent<Image>().sprite; // todo should probably be changed to itemImage
            }
        }

        if (equippedItem != null)
        {
            if (equippedItem.item != null)
            {
                equippedItemImage.sprite = equippedItem.item.iconSprite;
            }
        }
        
    }
    
    // ###############################
    // ITEM OPTION METHODS
    // ###############################
    public void ExamineOption() // called by itemOption
    {
        CloseItemOptionsPanel(); // close options, move selection and focus to examine view
        OpenExamineView();
    }
    public void DropOption() // called by itemOption
    {
        dropItemPanel.gameObject.SetActive(true);
        dropItemPanel.Open();
    }
    public void EquipOption()
    {
        equippedItem = selectedItem;
        print("Equipped "+equippedItemAnchor.name);
        Instantiate(equippedItem.item.modelPrefab, equippedItemAnchor);
        CloseItemOptionsPanel();
        selectedItem = null;
        UpdateIcons();
    }
    public void UnequipOption()
    {
        equippedItem = null;
        equippedItemImage.sprite = empty;
        Destroy(equippedItemAnchor.GetComponentInChildren<Transform>().gameObject);
        CloseItemOptionsPanel();
        UpdateIcons();
    }
    
    // ###############################
    // MISC & GETTERS
    // ###############################
    public int GetIdOfItemPanel()
    {
        return 0;
    }

    public Weapon TryShoot() // returns the weapon if the currentItem can be fired
    {
        if (equippedItem != null && equippedItem.amount > 0)
        {
            Weapon w = equippedItem.item as Weapon;
            equippedItem.amount--; // remove one bullet todo check if working
            return w;
        }
        return null;
    }
    public bool TryReload() // returns the weapon if the currentItem can be fired
    {
        if (equippedItem != null && equippedItem.amount < equippedItem.maxAmount)
        {
            Weapon w = equippedItem.item as Weapon;
            int bullets = takeAmmo(w.ammo, equippedItem.maxAmount - equippedItem.amount);
            if (bullets > 0)
            {
                equippedItem.amount = bullets;
                return true;
            }
        }
        return false;
    }
    public bool hasItem(Item item)
    {
        foreach (InventoryItem i in items)
        {
            if (i.item == item)
            {
                return true;
            }
        }
        return false;
    }
    public int takeAmmo(Item ammo, int needed)
    {
        for (int i = 0; i < 8; i++)
        {
            InventoryItem a = items[i];
            if (a.item == ammo)
            {
                if (a.amount > needed)
                {
                    a.amount -= needed;
                    return needed;
                }
                else // less or exactly
                {
                    int amountRet = a.amount;
                    a = null;
                    return amountRet;
                }
            }
        }
        return 0;
    }
}