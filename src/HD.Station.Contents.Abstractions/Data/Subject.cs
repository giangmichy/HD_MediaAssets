using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace HD.Station.Contents.Data
    {
    public partial class Subject
    {       
        public Subject() {
           // ContentSubjects = new HashSet<ContentSubject>();
        }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool Disabled { get; set; }
        public byte[]? Revision { get; set; }
        public string? Color { get; set; }
        //[IgnoreDataMember]
        //public virtual ICollection<ContentSubject>? ContentSubjects { get; set; }
    }
}
