using System;
using System.Collections.Generic;

namespace CareerLife.Data
{
    /// <summary>
    /// 求职系统数据模型 - 对应 TypeScript 的 JobHuntSystem.ts 中的类型定义
    /// </summary>

    [Serializable]
    public class Resume
    {
        public string Name = "求职者";
        public int Age = 24;
        public string Education = "bachelor";  // high_school, college, bachelor, master, phd
        public string School = "普通大学";
        public string Major = "计算机科学";
        public int Experience = 0;  // 工作年限
        public List<string> Skills = new() { "Python", "Office", "英语四级" };
        public List<string> Projects = new() { "毕业设计" };
        public int[] ExpectedSalary = { 8000, 15000 };
    }

    [Serializable]
    public class Company
    {
        public string Id;
        public string Name;
        public string Type;           // large, foreign, startup, mid, state
        public string Industry;
        public string Size;           // 10-50人, 50-200人, 200-500人, 500-1000人, 1000人以上
        public int Reputation;        // 1-5 星
        public int InterviewDifficulty;  // 1-5
        public int WorkLifeBalance;   // 1-5
        public string Description;
    }

    [Serializable]
    public class JobPosition
    {
        public string Id;
        public string CompanyId;
        public string Title;
        public string Department;
        public int[] SalaryRange;     // [min, max]
        public string Experience;     // "不限", "1-3年", "3-5年", "5年以上"
        public string Education;      // "不限", "大专", "本科", "硕士", "博士"
        public List<string> Requirements;
        public List<string> Benefits;
        public string Urgency;        // normal, urgent, asap
        public int MatchScore;        // 0-100 匹配度
    }

    [Serializable]
    public class Application
    {
        public string Id;
        public string JobId;
        public string CompanyId;
        public int AppliedDay;
        public ApplicationStatus Status;
        public List<InterviewRound> InterviewRounds = new();
        public OfferDetails OfferDetails;
    }

    public enum ApplicationStatus
    {
        Pending,           // 待处理
        Viewed,            // 已查看
        InterviewInvited,  // 邀请面试
        Interviewing,      // 面试中
        Offer,             // 已录用
        Rejected,          // 已拒绝
        Withdrawn          // 已撤回
    }

    [Serializable]
    public class InterviewRound
    {
        public int Round;
        public InterviewType Type;
        public InterviewStatus Status;
        public int ScheduledDay;
        public string ScheduledTime;
        public string InterviewerName;
        public string InterviewerRole;
        public int Score;  // 面试得分 0-100
    }

    public enum InterviewType
    {
        Phone,
        Video,
        Onsite
    }

    public enum InterviewStatus
    {
        Scheduled,
        InProgress,
        Passed,
        Failed
    }

    [Serializable]
    public class OfferDetails
    {
        public float BaseSalary;
        public float Bonus;
        public List<string> Benefits = new();
        public int ExpirationDay;
        public bool Negotiable;
        public OfferStatus Status;
    }

    public enum OfferStatus
    {
        Pending,
        Accepted,
        Declined,
        Expired
    }

    [Serializable]
    public class JobHuntStatus
    {
        public int CurrentDay = 1;
        public int UnemployedDays = 0;
        public float Savings = 50000f;
        public int Anxiety = 30;       // 0-100
        public int Confidence = 70;    // 0-100
        public int TotalApplications = 0;
        public int TotalInterviews = 0;
        public int TotalOffers = 0;
    }

    /// <summary>
    /// 求职系统事件数据
    /// </summary>
    [Serializable]
    public class JobHuntEvent
    {
        public string Type;  // application_viewed, interview_invited, application_rejected, offer_received, bankrupt, timeout
        public EventData Data;
    }

    [Serializable]
    public class EventData
    {
        public Company Company;
        public JobPosition Job;
        public Application Application;
        public string Reason;
    }

    /// <summary>
    /// 推进一天的结果
    /// </summary>
    [Serializable]
    public class DayAdvanceResult
    {
        public List<JobHuntEvent> Events = new();
        public int NewDay;
    }
}
