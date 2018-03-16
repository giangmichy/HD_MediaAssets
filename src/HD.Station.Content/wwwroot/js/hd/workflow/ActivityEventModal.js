define(["hd/workflow/FormHelper", 'kendo.panelbar.min', 'kendo.multiselect.min', 'kendo.numerictextbox.min', 'kendo.dropdownlist.min', 'kendo.mobile.switch.min'],
    function (FormHelper) {

        function WorkflowActivityEventModal(container, options) {
        var _this = container;
        options = options || {};
        var _options = $.extend({}, {
            contentTemplate: "eventModalContentTemplate",
            bodyTemplate: "eventModalBodyTemplate",
            _DataSource: [],
            DataSource: [],
        }, options);

        function Render(Event, Data) {
            // Destroy first          
            _options._DataSource = Event || [];
            
            Destroy();
            if (typeof Event=="undefined" || !Event || (typeof Event.length!="undefined" && Event.length==0)) return;
            //// bind the model to the container
            var template = kendo.template($("#" + _options.contentTemplate).html());
            
            var result = template(Event); //Pass the data to the compiled template
            $(_this).html(result); //display the result
            $(_this).find("form").html($("#" + _options.bodyTemplate).html());
            var dataSource = _options.CurrentAvailableActivitiesValueOptions();
            var tmp = $(_this).find("form select[name=WorkflowEvent\\.ResetNode\\[\\]]").kendoMultiSelect({
                dataTextField: "Label",
                dataValueField: "Value",
                dataSource: dataSource,
                autoBind: false,
            }).data("kendoMultiSelect");
            
            if (typeof Data != "undefined")
            {                
                var EventData = typeof Data[Event.Name]!="undefined"?Data[Event.Name]:{};
                FormHelper.parseObject($(_this), { WorkflowEvent: EventData });
            }
            $.validator.unobtrusive.parse($(_this).find("form"));
        }

        function Destroy() {
            $(_this).html("");
        }

        function UpdateGroupProperties(groupName, properties) {
            FormHelper.parseObject($("[data-group-name=" + groupName + "]"), properties);
        }

        function SerializeObject() {
            var groups = [];
            $(_this).find("[data-group-name]").each(function (index, element) {
                var group = {
                    Name: $(element).data("group-name"),
                    data: FormHelper.serializeObject($(element))
                };
                groups.push(group);
            });
            return groups;
        }

        function Init() {
            if (_options.DataSource) {
                Render(_options.DataSource);
            }
            if (_options.CanvasProperties) {
                UpdateGroupProperties("canvasProperties", _options.CanvasProperties);
            }
        }
        

        Init();
        return {
            Options: _options,
            Element: _this,
            Render: Render,
            UpdateGroupProperties: UpdateGroupProperties,
            Destroy: Destroy,
            SerializeObject: SerializeObject
        };
    }

    return {
        New: WorkflowActivityEventModal
    };
});