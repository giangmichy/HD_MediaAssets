define(["hd/workflow/FormHelper", 'kendo.panelbar.min', 'kendo.multiselect.min', 'kendo.numerictextbox.min', 'kendo.dropdownlist.min', 'kendo.mobile.switch.min'], function (FormHelper) {

    function Constructor(container, options) {
        var _this = container;
        options = options || {};
        console.log(options);
        _options = $.extend({}, {
            PanelTemplate: "WorkflowEventPanelTemplate",
            _DataSource: [],
            DataSource: []
        }, options);
        //console.log(_options);

        function RenderPanelPropertyGroups(groups) {
            // Destroy first
            _options._DataSource = groups || [];
            DestroyPanelPropertyGroups();

            //// bind the model to the container
            var template = kendo.template($("#" + _options.shapeProperitesPanelTemplate).html());
            var data = { groups: groups }; //A value in JavaScript/JSON
            var result = template(data); //Pass the data to the compiled template
            $(_this).html(result); //display the result
            // Init kendo component

            for (var j = 0; j < groups.length; j++) {
                var properties = groups[j].items;
                var panelContent = $("[data-group-name=" + groups[j].Name + "]");

                // Init event OnChange
                panelContent.change(function () {
                    if (typeof _options.OnGroupChange == "function") {
                        _options.OnGroupChange(this);
                    }
                });


                for (var i = 0; i < properties.length; i++) {
                    var field = properties[i];
                    var options = field.Options || {};
                    // get DataSource if it is function or function's name
                    var DataSource = field.ValueOptions || [];
                    var DataSourceFunction = field.ValueOptionsFunction;
                    if (typeof DataSourceFunction == "string") {
                        if (typeof _options[DataSourceFunction] == "function") {
                            DataSource = _options[DataSourceFunction]();
                        } else if (typeof _options[DataSourceFunction] == "object") {
                            DataSource = _options[DataSourceFunction];
                        }
                    }
                    field.ValueOptions = DataSource;

                    if (field.Type == "checkbox") {
                        options = $.extend({}, options, {
                            checked: field.Value
                        });

                        panelContent.find("input[name='" + field.Name + "']").kendoMobileSwitch(options);
                    } else if (field.Type == "select") {
                        options = $.extend({}, {
                            dataTextField: "Label",
                            dataValueField: "Value",
                            dataSource: DataSource,
                            index: 0,
                        }, options, {
                            value: field.Value
                        });

                        panelContent.find("input[name='" + field.Name + "']").kendoDropDownList(options);
                    } else if (field.Type == "multiple") {
                        options = $.extend({}, {
                            dataTextField: "Label",
                            dataValueField: "Value",
                            dataSource: DataSource,
                            autoBind: false,
                        }, options, {
                            value: field.Value
                        });
                        panelContent.find("input[name='" + field.Name + "']").kendoMultiSelect(options);
                    } else if (field.Type == "number") {
                        options = $.extend({}, options, {
                            value: field.Value
                        });

                        panelContent.find("input[name='" + field.Name + "']").kendoNumericTextBox(options);
                    } else {
                        panelContent.find("input[name='" + field.Name + "']").val(field.Value);
                    }
                }
            }
            // Init kendoPanelBar
            //$(_this).kendoPanelBar({
            //    expandMode: "multiple"
            //});
        }

        function DestroyPanelPropertyGroups() {
            //panelBar = $(_this).data("kendoPanelBar");
            //if (typeof panelBar != "undefined" && panelBar) {
            //    panelBar.destroy();
            //}
            $(_this).html("");
        }

        function UpdateGroupProperties(groupName, properties) {
            FormHelper.parseObject($("[data-group-name="+groupName+"]"),properties);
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
            //console.log(_options);
            if (_options.DataSource) {
                RenderPanelPropertyGroups(_options.DataSource);
            }
            if (_options.CanvasProperties) {
                UpdateGroupProperties("canvasProperties",_options.CanvasProperties);
            }
        }
        Init();
        return {
            Options: _options,
            Element: _this,
            RenderGroups: RenderPanelPropertyGroups,
            UpdateGroupProperties: UpdateGroupProperties,
            Destroy: DestroyPanelPropertyGroups,
            SerializeObject: SerializeObject,
        };
    }

    return {
        New: Constructor
    };
});