using System;
using System.Collections.Generic;

namespace ReleaseNotePdfGenerator_LINQ
{
    public class ReleaseNoteData
    {
        public string ApplicationName { get; set; }
        public string Version { get; set; }
        public DateTime ReleaseDate { get; set; }
        public List<RegisterField> RegisterFields { get; set; }
        public List<Enhancement> Enhancements { get; set; }
        public List<BugFix> BugFixes { get; set; }
    }

    public class RegisterField
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }

    public class Enhancement
    {
        public string Header { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
    }

    public class BugFix
    {
        public string Header { get; set; }
        public string Description { get; set; }
    }
}