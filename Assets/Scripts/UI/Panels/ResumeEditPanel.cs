using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CareerLife.Core;
using CareerLife.Data;

namespace CareerLife.UI.Panels
{
    /// <summary>
    /// 简历编辑面板 - 对应 TypeScript 的 ResumeEditScene.ts
    /// </summary>
    public class ResumeEditPanel : MonoBehaviour
    {
        [Header("输入字段")]
        [SerializeField] private TMP_InputField nameInput;
        [SerializeField] private TMP_InputField ageInput;
        [SerializeField] private TMP_Dropdown educationDropdown;
        [SerializeField] private TMP_Dropdown majorDropdown;
        [SerializeField] private TMP_InputField skillsInput;
        [SerializeField] private TMP_InputField experienceInput;

        [Header("按钮")]
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button randomButton;
        [SerializeField] private Button backButton;

        [Header("预览")]
        [SerializeField] private TextMeshProUGUI previewText;

        private Resume _resume;

        private readonly string[] _educationOptions = { "高中", "大专", "本科", "硕士", "博士" };
        private readonly string[] _majorOptions = { "计算机科学", "软件工程", "电子信息", "金融", "市场营销", "人力资源", "设计", "其他" };

        private readonly string[] _randomNames = { "张三", "李四", "王五", "赵六", "刘七", "陈八", "杨九", "周十" };
        private readonly string[] _randomSkills = { "Python", "Java", "C#", "JavaScript", "Unity", "数据分析", "项目管理", "沟通能力" };

        private void Start()
        {
            InitializeUI();
            LoadExistingResume();
        }

        private void InitializeUI()
        {
            // 初始化下拉菜单
            if (educationDropdown != null)
            {
                educationDropdown.ClearOptions();
                educationDropdown.AddOptions(new System.Collections.Generic.List<string>(_educationOptions));
                educationDropdown.onValueChanged.AddListener(_ => UpdatePreview());
            }

            if (majorDropdown != null)
            {
                majorDropdown.ClearOptions();
                majorDropdown.AddOptions(new System.Collections.Generic.List<string>(_majorOptions));
                majorDropdown.onValueChanged.AddListener(_ => UpdatePreview());
            }

            // 绑定输入事件
            if (nameInput != null) nameInput.onValueChanged.AddListener(_ => UpdatePreview());
            if (ageInput != null) ageInput.onValueChanged.AddListener(_ => UpdatePreview());
            if (skillsInput != null) skillsInput.onValueChanged.AddListener(_ => UpdatePreview());
            if (experienceInput != null) experienceInput.onValueChanged.AddListener(_ => UpdatePreview());

            // 绑定按钮
            if (confirmButton != null) confirmButton.onClick.AddListener(OnConfirm);
            if (randomButton != null) randomButton.onClick.AddListener(OnRandomGenerate);
            if (backButton != null) backButton.onClick.AddListener(OnBack);
        }

        private void LoadExistingResume()
        {
            var gameState = GameState.Instance;
            if (gameState != null)
            {
                _resume = gameState.GetResume();
                if (_resume != null)
                {
                    PopulateFields(_resume);
                }
                else
                {
                    _resume = new Resume();
                }
            }
            else
            {
                _resume = new Resume();
            }
            UpdatePreview();
        }

        private void PopulateFields(Resume resume)
        {
            if (nameInput != null) nameInput.text = resume.Name;
            if (ageInput != null) ageInput.text = resume.Age.ToString();

            if (educationDropdown != null)
            {
                int eduIndex = System.Array.IndexOf(_educationOptions, resume.Education);
                if (eduIndex >= 0) educationDropdown.value = eduIndex;
            }

            if (majorDropdown != null)
            {
                int majorIndex = System.Array.IndexOf(_majorOptions, resume.Major);
                if (majorIndex >= 0) majorDropdown.value = majorIndex;
            }

            if (skillsInput != null) skillsInput.text = string.Join(", ", resume.Skills);
            if (experienceInput != null) experienceInput.text = resume.Experience;
        }

        private void UpdatePreview()
        {
            if (previewText == null) return;

            string name = nameInput?.text ?? "";
            string age = ageInput?.text ?? "";
            string education = educationDropdown != null ? _educationOptions[educationDropdown.value] : "";
            string major = majorDropdown != null ? _majorOptions[majorDropdown.value] : "";
            string skills = skillsInput?.text ?? "";
            string experience = experienceInput?.text ?? "";

            previewText.text = $@"<b>简历预览</b>

<color=#4FC3F7>姓名:</color> {name}
<color=#4FC3F7>年龄:</color> {age}
<color=#4FC3F7>学历:</color> {education}
<color=#4FC3F7>专业:</color> {major}
<color=#4FC3F7>技能:</color> {skills}
<color=#4FC3F7>经历:</color> {experience}";
        }

        private void OnRandomGenerate()
        {
            // 随机生成简历
            if (nameInput != null) nameInput.text = _randomNames[Random.Range(0, _randomNames.Length)];
            if (ageInput != null) ageInput.text = Random.Range(22, 35).ToString();
            if (educationDropdown != null) educationDropdown.value = Random.Range(2, 5); // 本科到博士
            if (majorDropdown != null) majorDropdown.value = Random.Range(0, _majorOptions.Length);

            // 随机选择2-4个技能
            var selectedSkills = new System.Collections.Generic.List<string>();
            int skillCount = Random.Range(2, 5);
            var availableSkills = new System.Collections.Generic.List<string>(_randomSkills);
            for (int i = 0; i < skillCount && availableSkills.Count > 0; i++)
            {
                int index = Random.Range(0, availableSkills.Count);
                selectedSkills.Add(availableSkills[index]);
                availableSkills.RemoveAt(index);
            }
            if (skillsInput != null) skillsInput.text = string.Join(", ", selectedSkills);

            // 随机经历
            string[] experiences = { "应届毕业生", "1年工作经验", "2年工作经验", "3年以上工作经验" };
            if (experienceInput != null) experienceInput.text = experiences[Random.Range(0, experiences.Length)];

            UpdatePreview();
            NotificationManager.Instance?.Info("随机生成", "已随机生成简历信息");
        }

        private void OnConfirm()
        {
            // 验证输入
            if (string.IsNullOrWhiteSpace(nameInput?.text))
            {
                NotificationManager.Instance?.Warning("提示", "请输入姓名");
                return;
            }

            if (!int.TryParse(ageInput?.text, out int age) || age < 18 || age > 60)
            {
                NotificationManager.Instance?.Warning("提示", "请输入有效年龄 (18-60)");
                return;
            }

            // 构建简历
            _resume = new Resume
            {
                Name = nameInput.text.Trim(),
                Age = age,
                Education = educationDropdown != null ? _educationOptions[educationDropdown.value] : "本科",
                Major = majorDropdown != null ? _majorOptions[majorDropdown.value] : "计算机科学",
                Skills = skillsInput?.text.Split(new[] { ',', '，' }, System.StringSplitOptions.RemoveEmptyEntries),
                Experience = experienceInput?.text ?? ""
            };

            // 清理技能空白
            for (int i = 0; i < _resume.Skills.Length; i++)
            {
                _resume.Skills[i] = _resume.Skills[i].Trim();
            }

            // 保存到游戏状态
            var gameState = GameState.Instance;
            if (gameState != null)
            {
                gameState.SetResume(_resume);

                // 同步玩家名字
                var player = gameState.GetPlayer();
                if (player != null)
                {
                    player.Name = _resume.Name;
                }
            }

            NotificationManager.Instance?.Success("保存成功", "简历已保存，准备进入求职市场！");

            // 跳转到求职场景
            GameManager.Instance?.LoadScene("JobHunt");
        }

        private void OnBack()
        {
            GameManager.Instance?.LoadScene("Landing");
        }
    }
}
