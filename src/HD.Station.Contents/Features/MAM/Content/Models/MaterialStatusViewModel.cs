using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.Common.States;

namespace HD.Station.Contents.Models
{
    public class MaterialStatusViewModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Contextual { get; set; }
        public MaterialStatusViewModel()
        {

        }
        public MaterialStatusViewModel(State state)
        {
            Name = state.Name;
            Description = state.Description;
            Contextual = state.Contextual.GetCssName();
        }
    }
}
