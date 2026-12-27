using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MathProblems1 : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void PlayAgainScene2();

    [SerializeField] private List<TextMeshProUGUI> mathProblemFields;
    [SerializeField] private List<TMP_InputField> answerInputFields;

    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private TextMeshProUGUI _finalTimeText;
    [SerializeField] private GameObject _canvasMain;
    [SerializeField] private GameObject _canvasWin;
    [SerializeField] private CanvasGroup _canvasGroupWin;

    [SerializeField] private AudioSource incorrectSound;
    [SerializeField] private AudioSource correctSound;

    private float _elapsedTime = 0f;
    private bool _timerRunning = true;

    private void Start()
    {
        GenerateMathProblems();
        foreach (var inputField in answerInputFields)
        {
            inputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            inputField.characterLimit = 3;
            inputField.onValueChanged.AddListener(delegate { ResetColor(inputField); });
            inputField.onEndEdit.AddListener(delegate { CheckAnswer(inputField); });
        }

        StartCoroutine(UpdateTimer());
    }

    private void GenerateMathProblems()
    {
        foreach (var mathProblemField in mathProblemFields)
        {
            int num1, num2, num3, result;
            char operation1, operation2;

            do
            {
                do
                {
                    num1 = Random.Range(0, 100);
                    num2 = Random.Range(0, 100);
                    num3 = Random.Range(0, 100);
                } while (num1 == num2 || num2 == num3 || num1 == num3);

                operation1 = GetRandomOperation();
                operation2 = GetRandomOperation();

                result = CalculateResult(num1, operation1, num2, operation2, num3);
            } while (result < 0 || result > 999);

            mathProblemField.text = $"{num1} {operation1} {num2} {operation2} {num3} = ";
        }
    }

    private char GetRandomOperation()
    {
        return Random.Range(0, 2) == 0 ? '+' : '-';
    }

    private int CalculateResult(int num1, char operation1, int num2, char operation2, int num3)
    {
        // Apply the first operation
        int intermediateResult = ApplyOperation(num1, operation1, num2);

        // Apply the second operation
        int finalResult = ApplyOperation(intermediateResult, operation2, num3);

        return finalResult;
    }

    private int ApplyOperation(int a, char operation, int b)
    {
        switch (operation)
        {
            case '+': return a + b;
            case '-': return a - b;
            default: return a;
        }
    }

    private void ResetColor(TMP_InputField inputField)
    {
        inputField.image.color = Color.white;
    }

    private void CheckAnswer(TMP_InputField inputField)
    {
        int index = answerInputFields.IndexOf(inputField);
        string problem = mathProblemFields[index].text.Replace(" = ", "");
        string[] parts = problem.Split(' ');
        int num1 = int.Parse(parts[0]);
        char operation1 = parts[1][0];
        int num2 = int.Parse(parts[2]);
        char operation2 = parts[3][0];
        int num3 = int.Parse(parts[4]);

        int correctAnswer = CalculateResult(num1, operation1, num2, operation2, num3);

        int userAnswer;
        bool isNumber = int.TryParse(inputField.text, out userAnswer);

        if (inputField.text.Length == 0)
        {
            inputField.image.color = Color.white;
        }
        else if (isNumber && userAnswer == correctAnswer)
        {
            inputField.image.color = Color.green;
        }
        else
        {
            inputField.image.color = Color.red;
        }
    }

    private IEnumerator UpdateTimer()
    {
        while (_timerRunning)
        {
            _elapsedTime += Time.deltaTime;
            int minutes = Mathf.FloorToInt(_elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(_elapsedTime % 60f);
            _timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            yield return null;
        }
    }

    public void StopGameBtn()
    {
        if (AreAllFieldsGreen())
        {
            StartCoroutine(FadeIn());
            _timerRunning = false;
            int minutes = Mathf.FloorToInt(_elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(_elapsedTime % 60f);
            if (Language.Instance.CurrentLanguage == "ru")
            {
                _finalTimeText.text = $"Ваше время: {minutes} минут {seconds} секунд";
            }
            else if (Language.Instance.CurrentLanguage == "en")
            {
                _finalTimeText.text = $"Your time: {minutes} minutes {seconds} seconds";
            }
            else if (Language.Instance.CurrentLanguage == "tr")
            {
                _finalTimeText.text = $"Zamanınız: {minutes} dakika {seconds} saniye";
            }
            else
            {
                _finalTimeText.text = $"Your time: {minutes} minutes {seconds} seconds";
            }
        }
        else
        {
            incorrectSound.Play();
        }
    }

    private bool AreAllFieldsGreen()
    {
        foreach (var inputField in answerInputFields)
        {
            if (inputField.image.color != Color.green)
            {
                return false;
            }
        }
        return true;
    }

    private IEnumerator FadeIn()
    {
        correctSound.Play();
        _canvasMain.SetActive(false);
        _canvasWin.SetActive(true);
        float _elapsedTime = 0f;
        while (_elapsedTime < 3f)
        {
            _canvasGroupWin.alpha = Mathf.Lerp(0f, 1f, _elapsedTime / 3f);
            _elapsedTime += Time.deltaTime;
            yield return null;
        }
        _canvasGroupWin.alpha = 1f;
    }

    public void ShowAdvBtn()
    {
        AudioManager.Instance.PauseMusic();
        PlayAgainScene2();
    }

    public void ChooseLevel()
    {
        SceneManager.LoadScene("ChooseLevel");
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        AudioManager.Instance.ResumeMusic();
    }
}
