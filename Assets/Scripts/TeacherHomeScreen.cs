using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Proyecto26;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TeacherHomeScreen : MonoBehaviour
{
    [SerializeField] private Button logOutButton;

    [SerializeField] private TMP_InputField departmentInput;
    [SerializeField] private TMP_InputField semesterInput;
    [SerializeField] private Button confirmViewButton;

    [SerializeField] private GameObject viewScreen;

    [SerializeField] private Button notesButtonPrefab;
    [SerializeField] private Transform notesHolder;
    [SerializeField] private GameObject notesScreen;
    [SerializeField] private Button createNoteBtn;

    [SerializeField] private Button subjectButtonPrefab;
    [SerializeField] private Transform subjectHolder;
    [SerializeField] private GameObject subjectScreen;
    [SerializeField] private GameObject createSubjectScreen;
    [SerializeField] private Button createSubjectBtn;
    
    [SerializeField] private TMP_InputField subjectNameInput;
    [SerializeField] private TMP_InputField subjectIdInput;
    [SerializeField] private Button createSubjectSubmitBtn;
    
    [SerializeField] private GameObject createNoteScreen;
    [SerializeField] private TMP_InputField noteNameInput;
    [SerializeField] private Button uploadFileSubmitBtn;
    [SerializeField] private Button createNoteSubmitBtn;
    [SerializeField] private TMP_Text noteUrlText;

    [SerializeField] private Button backButton;

    private Note selectedNote;
    private Subject selectedSubject;
    private Semister selectedSemester;
    private Department selectedDepartment;
    private AppData appData;

    private void Start()
    {
        logOutButton.onClick.RemoveAllListeners();
        logOutButton.onClick.AddListener(() =>
        {
            PlayerPrefs.DeleteAll();
            SceneManager.LoadScene("Login");
        });

        ShowViewScreen();
    }

    private void ShowViewScreen()
    {
        ResetPages();
        viewScreen.SetActive(true);
        departmentInput.text = "";
        semesterInput.text = "";
        confirmViewButton.onClick.RemoveAllListeners();
        confirmViewButton.onClick.AddListener(() =>
        {
            if (string.IsNullOrEmpty(departmentInput.text) || string.IsNullOrEmpty(semesterInput.text))
                BottomPopup.Instance.Show(new BottomPopupInfo("Please fill all the fields"));
            else ShowSubjectScreen();
        });
    }

    private void ShowSubjectScreen()
    {
        ResetPages();
        subjectScreen.SetActive(true);
        backButton.gameObject.SetActive(true);
        backButton.onClick.RemoveAllListeners();
        backButton.onClick.AddListener(() => ShowViewScreen());
        foreach (Transform child in subjectHolder) Destroy(child.gameObject);
        RestClient.Get<AppData>("https://educonnect-nhce-default-rtdb.asia-southeast1.firebasedatabase.app/.json").Then(
            (resp) =>
            {
                appData = resp;
                foreach (var dept in appData.Departments)
                {
                    if (dept.Id == departmentInput.text)
                    {
                        selectedDepartment = dept;
                        foreach (var sem in dept.Semisters)
                        {
                            if (sem.Number == int.Parse(semesterInput.text))
                            {
                                selectedSemester = sem;
                                foreach (var sub in sem.Subjects)
                                {
                                    var subBtn = Instantiate(subjectButtonPrefab, subjectHolder);
                                    subBtn.transform.GetChild(0).GetComponent<TMP_Text>().text = sub.Name;
                                    subBtn.transform.GetChild(1).GetComponent<TMP_Text>().text = sub.Id;
                                    subBtn.onClick.AddListener(() =>
                                    {
                                        selectedSubject = sub;
                                        ShowNotesScreen();
                                    });
                                }

                                break;
                            }
                        }
                        break;
                    }
                }
            });

        createSubjectBtn.onClick.RemoveAllListeners();
        createSubjectBtn.onClick.AddListener(() =>
        {
            createSubjectScreen.gameObject.SetActive(true);
            backButton.gameObject.SetActive(true);
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(() => ShowSubjectScreen());
            createSubjectSubmitBtn.onClick.RemoveAllListeners();
            createSubjectSubmitBtn.onClick.AddListener(() =>
            {
                selectedSubject = new Subject
                {
                    Name = subjectNameInput.text,
                    Id = subjectIdInput.text,
                    Notes = new List<Note>()
                };
                
                if (selectedSemester == null)
                {
                    selectedSemester = new Semister
                    {
                        Number = int.Parse(semesterInput.text),
                        Subjects = new List<Subject>()
                    };
                }
                if(selectedDepartment == null)
                {
                    selectedDepartment = new Department
                    {
                        Id = departmentInput.text,
                        Semisters = new List<Semister>()
                    };
                }
                if(appData == null) appData = new AppData();
                if (appData.Departments == null) appData.Departments = new List<Department>();
                appData.Departments.Add(selectedDepartment);
                
                if(selectedDepartment.Semisters == null) selectedDepartment.Semisters = new List<Semister>();
                selectedDepartment.Semisters.Add(selectedSemester);
                
                if(selectedSemester.Subjects == null) selectedSemester.Subjects = new List<Subject>();
                selectedSemester.Subjects.Add(selectedSubject);
                if(RestClient.DefaultRequestHeaders.ContainsKey("Content-Type"))
                    RestClient.DefaultRequestHeaders.Remove("Content-Type");
                RestClient.DefaultRequestHeaders.Add("Content-Type", "application/json");
                RestClient.Put("https://educonnect-nhce-default-rtdb.asia-southeast1.firebasedatabase.app/.json",
                    appData).Then((resp) =>
                {
                    ShowSubjectScreen();
                });
            });
        });
    }

    private void ShowNotesScreen()
    {
        ResetPages();
        notesScreen.SetActive(true);
        backButton.gameObject.SetActive(true);
        backButton.onClick.RemoveAllListeners();
        backButton.onClick.AddListener(() => ShowSubjectScreen());
        foreach (Transform child in notesHolder) Destroy(child.gameObject);
        foreach (var notea in selectedSubject.Notes)
        {
            var note = Instantiate(notesButtonPrefab, notesHolder);
            note.transform.GetChild(0).GetComponent<TMP_Text>().text = notea.Name;
            note.transform.GetChild(1).GetComponent<TMP_Text>().text = notea.Url;
            note.onClick.AddListener(() =>
            {
                selectedNote = notea;
                StartCoroutine(OpenPdf());
            });
        }
        noteUrlText.gameObject.SetActive(false);
        uploadFileSubmitBtn.onClick.RemoveAllListeners();
        uploadFileSubmitBtn.onClick.AddListener(() =>
        {
            NativeFilePicker.RequestPermission(true);
            NativeFilePicker.PickFile((path) =>
            {
                noteUrlText.text = Path.GetFileName(path);
                noteUrlText.gameObject.SetActive(true);
            }, ".pdf");
        });
        createNoteBtn.onClick.RemoveAllListeners();
        createNoteBtn.onClick.AddListener(() =>
        {
            createNoteScreen.gameObject.SetActive(true);
            backButton.gameObject.SetActive(true);
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(() => ShowNotesScreen());
            createNoteSubmitBtn.onClick.RemoveAllListeners();
            createNoteSubmitBtn.onClick.AddListener(() =>
            {
                selectedNote = new Note()
                {
                    Name = noteNameInput.text,
                    Url = "https://firebasestorage.googleapis.com/v0/b/educonnect-nhce.firebasestorage.app/o/22AIM53_Module3.pdf"
                };
                selectedSubject.Notes.Add(selectedNote);
                if(RestClient.DefaultRequestHeaders.ContainsKey("Content-Type"))
                    RestClient.DefaultRequestHeaders.Remove("Content-Type");
                RestClient.DefaultRequestHeaders.Add("Content-Type", "application/json");
                RestClient.Put("https://educonnect-nhce-default-rtdb.asia-southeast1.firebasedatabase.app/.json",
                    appData).Then((resp) =>
                {
                    ShowNotesScreen();
                });
            });
        });
    }

    public IEnumerator OpenPdf()
    {
        UnityWebRequest request = UnityWebRequest.Get(selectedNote.Url);
        yield return request.SendWebRequest();

        if (request.isNetworkError || request.isHttpError)
        {
            Debug.Log(request.error);
        }
        else
        {
            string path = Application.persistentDataPath;
            string savePath =  path + "/SavedNotes/";
            if(!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
            }       
            string[] temp = selectedNote.Url.Split('/');
            string x = Path.Combine(savePath,temp[temp.Length-1]);
            System.IO.File.WriteAllBytes (x, request.downloadHandler.data);
            //print(request.downloadHandler.data);
            //print(x);
            //Application.OpenURL("file:///"+x);
            Application.OpenURL(selectedNote.Url);
        }
    }

    private void ResetPages()
    {
        viewScreen.SetActive(false);
        subjectScreen.SetActive(false);
        notesScreen.SetActive(false);
        backButton.gameObject.SetActive(false);
        createSubjectScreen.SetActive(false);
        createNoteScreen.SetActive(false);
    }
    [Serializable]
    public class AppData
    {
        public List<Department> Departments;
    }

    [Serializable]
    public class Department
    {
        public string Id;
        public List<Semister> Semisters;
    }
    [Serializable]
    public class Semister
    {
        public int Number;
        public List<Subject> Subjects;
    }
    [Serializable]
    public class Subject
    {
        public string Name;
        public string Id;
        public List<Note> Notes;
    }
    [Serializable]
    public class Note
    {
        public string Name;
        public string Url;
    }
}
