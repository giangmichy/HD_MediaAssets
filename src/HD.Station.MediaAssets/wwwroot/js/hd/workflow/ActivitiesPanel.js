define(["hd/workflow/FormHelper", "hd/workflow/Utils", "hd/workflow/Variables", 'kendo.dataviz.min'], function (FormHelper, Utils, Variables) {
    var ActivityStatus = Variables["ActivityStatus"];
    function WorkflowActivityPanel(container, options) {
        var _this = container;
        options = options || {};
        var _options = $.extend({}, {
            _DataSource: [],
            DataSource: []
        }, options);
        /* Define ActivityData: Data structure for an activity
        *   Auto generate ActivityProperties, CanvasProperties
            Input:
            [
                {
                    Version: 1,                
                    ActivityType: {
                        ActivityTypeId: 2,
                        Name: "Background"
                    },
                    External: {
                        ExternalId: 2,
                        Name: "Web format"
                    },
                    DesignData: {
                        DataShape: '{"width":160,"height":60,"type":"rectangle"}',
                        Classes: 'shapeItem rectangle small',
                        Properties: [
                            {   // Property object
                                Group: {
                                    Name: "OnSuccess",
                                    Description: "On Success",
                                    Roles: "events",
                                    Order: 2
                                },
                                Name: "OnSuccessResetNode",
                                Label: "Reset nodes",
                                Type: "multiple",
                                Classes: "",
                                Value: [],
                                ValueOptions: "CurrentAvailableActivitiesValueOptions"
                            },
                            {   // Property object
                                Group: {
                                    Name: "canvasProperties",
                                    Description: "Canvas properties",
                                    Roles: "canvas properties",
                                    Order: 0
                                },
                                Name: "shapeWidth",
                                Label: "Width",
                                Type: "numeric",
                                Classes: "",
                                Value: 0
                            },
                            {   // Property object
                                Group: {
                                    Name: "activityProperties",
                                    Description: "Acivity properties",
                                    Roles: "activity properties",
                                    Order: 1,
                                    Expanded: true,
                                    Selected: true
                                },
                                Name: "Name",
                                Label: "Name",
                                Type: "text",
                                Classes: "k-input",
                                Value: activity.Name,
                                Disabled: true
                            }
                            ...
                        ]
                    }
                }
                ...
            ]
        *   After that, Activity.DesignData.Properties will be grouped
            by it's Group.Name property, sort by Group.Order, asc
            Properties: [
                            {
                                Name: "activityProperties",
                                groupObject:{
                                    Name: "activityProperties",
                                    Description: "Acivity properties",
                                    Roles: "activity properties",
                                    Order: 1,
                                    Expanded: true,
                                    Selected: true
                                },
                                items:[ // property objects with the same group
                                    {Property object},
                                    {Property object}
                                    ...
                                ]
                            }
                        ]
        *   Use Activity.DesignData.Properties.Item[i].groupObject to render ActivityPropertiesPanelBar
        *   Use Activity.DesignData.Properties.Item[i].items to render property fields of ActivityPropertiesPanelBar    
        */
        var ActivityData = function (o) {
            var DesignData = function (o) {
                o.toString = function () {
                    return JSON.stringify(this);
                }
                o.DataShape.toString = function () {
                    return JSON.stringify(this);
                }
                return o;
            };
            var RoleMap = {
                number: "numerictextbox",
                text: "text",
                select: "dropdownlist",
                multiple: "multiselect",
                checkbox: "switch"
            };

            var activity = $.extend({}, o);

            activity.DesignData = new DesignData(activity.DesignData);

            var CanvasProperties = [
                    {
                        Group: {
                            Name: "CanvasProperties",
                            Description: "Canvas properties",
                            Roles: "canvas properties",
                            Order: 0
                        },
                        Name: "CanvasProperties.width",
                        Label: "Width",
                        Type: "number",
                        Classes: "",
                        Value: 0
                    },
                    {
                        Group: {
                            Name: "CanvasProperties",
                            Description: "Canvas properties",
                            Roles: "canvas properties",
                            Order: 0
                        },
                        Name: "CanvasProperties.height",
                        Label: "Height",
                        Type: "number",
                        Classes: "",
                        Value: 0
                    },
                    {
                        Group: {
                            Name: "CanvasProperties",
                            Description: "Canvas properties",
                            Roles: "canvas properties",
                            Order: 0
                        },
                        Name: "CanvasProperties.x",
                        Label: "Position X",
                        Type: "number",
                        Classes: "",
                        Value: 0
                    },
                    {
                        Group: {
                            Name: "CanvasProperties",
                            Description: "Canvas properties",
                            Roles: "canvas properties",
                            Order: 0
                        },
                        Name: "CanvasProperties.y",
                        Label: "Position Y",
                        Type: "number",
                        Classes: "",
                        Value: 0
                    }
            ]
            ;

            var GenerateBaseProperties = [
                        
            ];
            GenerateBaseProperties.push({
                Group: {
                    Name: "ActivityProperties",
                    Description: "Acivity properties",
                    Roles: "activity properties",
                    Order: 1,
                    Expanded: true,
                    Selected: true
                },
                Name: "ActivityProviderId",
                Label: "Provider",
                Type: "select",
                Classes: "",
                Value: activity.ActivityProvider.Id,
                Disabled: true,
                ValueOptions: [
                    { Value: activity.ActivityProvider.Id, Label: activity.ActivityProvider.Description },
                ]
            });
            GenerateBaseProperties.push({
                Group: {
                    Name: "ActivityProperties"
                },
                Name: "SourceActivitiesRequired",
                Label: "Sources required",
                Type: "multiple",
                Classes: "",
                Value: [],
                ValueOptions: [],
                ValueOptionsFunction: "SourceActivitiesValueOptions"
            });

            GenerateBaseProperties.push({
                Group: {
                    Name: "ActivityProperties"
                },
                Name: "StatesRequired",
                Label: "States required",
                Type: "multiple",
                Classes: "",
                Value: [],
                ValueOptions: ActivityStatus,
            });

            var Properties = activity.DesignData.Properties || [];
            var BaseProperties = [];
            BaseProperties = $.merge(CanvasProperties, BaseProperties);
            BaseProperties = $.merge(GenerateBaseProperties, BaseProperties);
            
            for (var i = 0; i < BaseProperties.length; i++) {
                BaseProperties[i].Role = RoleMap[BaseProperties[i].Type];
            }
            //console.log(Properties);
            activity.CanvasProperties = activity.DesignData.DataShape;
            activity.SourceActivitiesRequired = [];
            activity.DesignData.BaseProperties = Utils.Grouping(BaseProperties, { field: "Group.Name", dir: "asc", order: "Order" });
            activity.DesignData.Properties = Utils.Grouping(Properties, { field: "Group.Name", dir: "asc", order: "Order" });

            activity.serialize = function () {
                return JSON.stringify(this);
            }
            return activity;
        }

        function ConvertToActivityDataArray(activitiesData) {
            for (var i = 0; i < activitiesData.length; i++) {
                activitiesData[i] = new ActivityData(activitiesData[i]);
            }
            return activitiesData;
        }

        /* Init ShapesPanelBar
        *   Get ActivityData 
        */
        function InitShapesPanelBar() {

            //Use Activity.ActivityType.Name to grouping activity data
            var activitiesData = Utils.Grouping(ConvertToActivityDataArray(_options.DataSource),
                { field: "ActivityProvider.Name", dir: "asc", order: "DesignData.Order" },
                { order: "DesignData.Order" }
                );
            
            //console.log("activitiesData", activitiesData);
            /*
            activitiesData: [
                                {
                                    Name: "Basic",
                                    groupObject:{ // ActivityType object
                                        ActivityTypeId: 1,
                                        Name: "Basic"
                                    },
                                    items:[ // Activity objects with the same ActivityType
                                        {Activity object},
                                        {Activity object}
                                        ...
                                    ]
                                }
                            ]
            */

            var viewModel = kendo.observable({ groups: activitiesData });
            // bind the model to the container
            kendo.bind($(_this), viewModel);

            //$(_this).kendoPanelBar({
            //    expandMode: "multiple"
            //}).getKendoPanelBar().expand(">li", false);
            $(_this).data("activities", _options.DataSource);
            $(_this).find(".media").kendoDraggable({
                hint: function () {
                    var hint = this.element.find("svg").clone();
                    hint.attr("height", 80);
                    hint.attr("width", 80);
                    hint.data("shapeText", this.element.find(".media-body").text().trim());
                    hint.data("activity", this.element.data("activity"));
                    hint.data("shape", this.element.data("shape"));
                    return hint;
                }
            });
        }

        return {
            Init: InitShapesPanelBar,
            Options: _options,
            PanelBar: _this
        }
    }

    return {
        New: WorkflowActivityPanel
    };
});