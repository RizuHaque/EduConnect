using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Proyecto26;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomeScreen : MonoBehaviour
{
    [SerializeField] private Button logOutButton;
    
    //profile
    [SerializeField] private TMP_Text name;
    [SerializeField] private TMP_Text name2;
    [SerializeField] private TMP_Text department;
    [SerializeField] private TMP_Text semester;
    [SerializeField] private TMP_Text usn;
    
    //notes
    [SerializeField] private Transform subjectHolder;
    [SerializeField] private Button subjectButtonPrefab;
    [SerializeField] private Button notesButtonPrefab;
    [SerializeField] private GameObject subjectScreen;
    [SerializeField] private GameObject notesScreen;
    [SerializeField] private Transform notesHolder;
    [SerializeField] private Button notesBackButton;
    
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
        NotesCentered();
    }
    public void PanelCentered(int x, int y)
    {
        switch (x)
        {
            case 0:
                NotesCentered();
                break;
            case 2:
                print("Showing result view");
                // resultView.Show();
                var webViewGameObject = new GameObject("UniWebView");
                var webView = webViewGameObject.AddComponent<UniWebView>();
                webView.Frame = new Rect(0, 0, Screen.width, Screen.height);
                webView.Load("https://eresults.newhorizonindia.edu/");
                webView.Show();
                webView.EmbeddedToolbar.Show();
                break;
            case 3:
                //profile
                name.text = PlayerPrefs.GetString("name");
                name2.text = PlayerPrefs.GetString("name");
                department.text = PlayerPrefs.GetString("department") + " Department";
                semester.text = PlayerPrefs.GetInt("semester") + GetOrdinalSuffix(PlayerPrefs.GetInt("semester")) + " Semester";
                usn.text = PlayerPrefs.GetString("usn");
                break;
        }
    }

    private void NotesCentered()
    {
        subjectScreen.SetActive(true);
        notesBackButton.gameObject.SetActive(false);
        notesScreen.SetActive(false);
        foreach (Transform child in subjectHolder) Destroy(child.gameObject);
        RestClient.Get<AppData>("https://educonnect-nhce-default-rtdb.asia-southeast1.firebasedatabase.app/.json").Then(
            (resp) =>
            {
                appData = resp;
                foreach (var dept in appData.Departments)
                {
                    if (dept.Id == PlayerPrefs.GetString("department"))
                    {
                        print(dept.Id + PlayerPrefs.GetString("department"));
                        selectedDepartment = dept;
                        foreach (var sem in dept.Semisters)
                        {
                            if (sem.Number == PlayerPrefs.GetInt("semester"))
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
    }
    private void ShowNotesScreen()
    {
        ResetPages();
        notesScreen.SetActive(true);
        notesBackButton.gameObject.SetActive(true);
        notesBackButton.onClick.RemoveAllListeners();
        notesBackButton.onClick.AddListener(() => NotesCentered());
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
    }
    private void ResetPages()
    {
        subjectScreen.SetActive(false);
        notesScreen.SetActive(false);
        notesBackButton.gameObject.SetActive(false);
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
    private static string GetOrdinalSuffix(int num)
    {
        string number = num.ToString();
        if (number.EndsWith("11")) return "th";
        if (number.EndsWith("12")) return "th";
        if (number.EndsWith("13")) return "th";
        if (number.EndsWith("1")) return "st";
        if (number.EndsWith("2")) return "nd";
        if (number.EndsWith("3")) return "rd";
        return "th";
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
