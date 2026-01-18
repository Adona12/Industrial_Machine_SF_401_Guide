using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class MachineDataPoller : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI step1;
    public TextMeshProUGUI step2;
    public TextMeshProUGUI step3;
    public TextMeshProUGUI step4;
    public TextMeshProUGUI step5;

    public GameObject errorSixAnim;
    public GameObject errorSevenAnim;
    public GameObject errorEightAnim;
    public GameObject normalState;
    public GameObject errorState;
    public GameObject stepsContainer;

    private string url = "http://130.130.130.201:1880/machine/latest";

    // Unity-safe: class-level private field
    private readonly Dictionary<int, List<string>> _stepsMap = new Dictionary<int, List<string>>
    {
        {
            6, new List<string>
            {
                "Lift the pallet container",
                "Insert the pallets",
                "Make sure pallets are filled in both the containers",
                "Put the pallet container in place",
                "Click on reset"
            }
        },
        {
            7, new List<string>
            {
                "Lift the square canister container",
                "Insert the square canister",
                "Drop the canister container",
                "Click on reset"
            }
        },
        {
            8, new List<string>
            {
                "Lift the square canister container",
                "Insert the square canister",
                "Drop the canister container",
                "Click on reset"
            }
        }
    };

    // Optional: store step UI in an array so we can loop
    private TextMeshProUGUI[] _stepTexts;

    void Start()
    {
        _stepTexts = new[] { step1, step2, step3, step4, step5 };
        ClearSteps();
        StartCoroutine(PollData());
    }

    private void UpdateStepsForError(int errorCode)
    {
        // Clear first so old steps don't linger when fewer steps exist
        ClearSteps();

        if (_stepsMap.TryGetValue(errorCode, out var steps) && steps != null)
        {
            int count = Mathf.Min(steps.Count, _stepTexts.Length);

            for (int i = 0; i < count; i++)
            {
                // Safety: skip null UI refs
                if (_stepTexts[i] == null) continue;

                _stepTexts[i].text = $"{steps[i]}";
            }
        }
    }

    private void ClearSteps()
    {
        if (_stepTexts == null) return;

        for (int i = 0; i < _stepTexts.Length; i++)
        {
            if (_stepTexts[i] != null)
                _stepTexts[i].text = "";
        }
    }

    IEnumerator PollData()
    {
        while (true)
        {
            UnityWebRequest request = UnityWebRequest.Get(url);
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string rawJson = request.downloadHandler.text;

                CodeValueWrapper data = JsonUtility.FromJson<CodeValueWrapper>(rawJson);

                if (data == null || data.codevalue == null)
                {
                  
                    titleText.text = "Invalid JSON format";
                    stepsContainer.SetActive(false);
                    normalState.SetActive(false);
                    errorState.SetActive(true);
                    errorSixAnim.SetActive(false);
                    errorSevenAnim.SetActive(false);
                    errorEightAnim.SetActive(false);
                    ClearSteps();
                }
                else
                {
                    int code = data.codevalue.value;

                    // Default: no steps unless we set them for a known error
                    ClearSteps();

                
                    if (code == 6)
                    {
                        UpdateStepsForError(6);
                        errorState.SetActive(true);
                        normalState.SetActive(false);
                        stepsContainer.SetActive(true);
                        titleText.text = "Pallet is missing";
                        errorSixAnim.SetActive(true);
                        errorSevenAnim.SetActive(false);
                        errorSixAnim.SetActive(false);
                    

                        
                    }
                    else if (code == 7)
                    {
                        UpdateStepsForError(7);
                        errorState.SetActive(true);
                        normalState.SetActive(false);
                        stepsContainer.SetActive(true);
                        errorSixAnim.SetActive(false);
                        errorSevenAnim.SetActive(true);
                        errorEightAnim.SetActive(false);
                        titleText.text = "Missing Round Canisters";
                       
    

                       
                    }
                    else if (code == 8)
                    {
                        UpdateStepsForError(8);
                        normalState.SetActive(false);
                        errorState.SetActive(true);
                        stepsContainer.SetActive(true);
                        errorSixAnim.SetActive(false);
                        errorSevenAnim.SetActive(false);
                        errorEightAnim.SetActive(true);
                        titleText.text = "Missing Square Canisters";
                       

                        
                    }
                    else if (code == 58)
                    {
                        errorState.SetActive(true);
                        normalState.SetActive(false);
                        titleText.text = "Emergency Status";
                        stepsContainer.SetActive(false);
                        errorSixAnim.SetActive(false);
                        errorSevenAnim.SetActive(false);
                        errorEightAnim.SetActive(false);

                        ClearSteps();


                    }
                    else
                    {
                        ClearSteps();
                        errorSixAnim.SetActive(false);
                        errorSevenAnim.SetActive(false);
                        errorEightAnim.SetActive(false);
                        errorState.SetActive(false);
                        normalState.SetActive(true);
                    }
                }
            }
            else
            {
                errorState.SetActive(true);
                normalState.SetActive(false);
                titleText.text = "Invalid Request";
                stepsContainer.SetActive(false);
                errorSixAnim.SetActive(false);
                errorSevenAnim.SetActive(false);
                errorEightAnim.SetActive(false);
                
                ClearSteps();
            }

            yield return new WaitForSeconds(3f);
        }
    }
}

[System.Serializable]
public class CodeValueWrapper
{
    public CodeValue codevalue;
}

[System.Serializable]
public class CodeValue
{
    public string name;
    public string time;
    public int value;
    public string machine;
}
