using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Login : MonoBehaviour
{
    [SerializeField] private GameObject getStartedPage;
    [SerializeField] private GameObject studentInfoPage;
    [SerializeField] private Button studentButton;
    [SerializeField] private Button teacherButton;
    [SerializeField] private Button backButton;
    
    [SerializeField] private TMP_InputField studentDepartmentInput;
    [SerializeField] private TMP_InputField studentNameInput;
    [SerializeField] private TMP_InputField studentUsnInput;
    [SerializeField] private TMP_InputField studentSemesterInput;
    [SerializeField] private Button studentHomeButton;
    
    private void Start()
    {
        if(PlayerPrefs.HasKey("isTeacher")) 
            SceneManager.LoadScene(PlayerPrefs.GetInt("isTeacher") == 1 ? "TeacherHome" : "StudentHome");
        
        backButton.gameObject.SetActive(false);
        studentButton.onClick.RemoveAllListeners();
        studentButton.onClick.AddListener(() =>
        {
            ResetPages();
            studentInfoPage.SetActive(true);
            backButton.gameObject.SetActive(true);
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(() =>
            {
                ResetPages();
                getStartedPage.SetActive(true);
                backButton.gameObject.SetActive(false);
            });
        });
        teacherButton.onClick.RemoveAllListeners();
        teacherButton.onClick.AddListener(() =>
        {
            PlayerPrefs.SetInt("isTeacher", 1);
            SceneManager.LoadScene("TeacherHome");
        });
        
        studentHomeButton.onClick.RemoveAllListeners();
        studentHomeButton.onClick.AddListener(() =>
        {
            if(string.IsNullOrEmpty(studentDepartmentInput.text) 
               || string.IsNullOrEmpty(studentSemesterInput.text)
               || string.IsNullOrEmpty(studentNameInput.text)
               || string.IsNullOrEmpty(studentUsnInput.text))
            {
                BottomPopup.Instance.Show(new BottomPopupInfo("Please fill all the fields"));
            }
            else
            {
                PlayerPrefs.SetString("department", studentDepartmentInput.text);
                PlayerPrefs.SetInt("semester", int.Parse(studentSemesterInput.text));
                PlayerPrefs.SetString("name", studentNameInput.text);
                PlayerPrefs.SetString("usn", studentUsnInput.text);
                PlayerPrefs.SetInt("isTeacher", 0);
                SceneManager.LoadScene("StudentHome");
            }
        });
    }
    private void ResetPages()
    {
        getStartedPage.SetActive(false);
        studentInfoPage.SetActive(false);
    }
}
