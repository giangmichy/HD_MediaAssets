define(["hd/workflow/FormHelper", "hd/workflow/Utils", "hd/workflow/Variables", "kendo.dataviz.diagram.min"], function (FormHelper, Utils, Variables) {
    var ActivityStatus = Variables["ActivityStatus"];
    function WorkflowDesigner(container, options) {
        var _this = container;
        options = options || {};
        var _options = $.extend({}, {
            DataSource: {shapes:[],connections:[]},
            OnDiagramRemove: OnDiagramRemove,
            OnDiagramSelect: null,
            OnShapesAdded: null,
            GetPropertiesFormData: function () { return [];}
        }, options);
        var Shape = kendo.dataviz.diagram.Shape,
        Connection = kendo.dataviz.diagram.Connection,
        Rect = kendo.dataviz.diagram.Rect,
        Point = kendo.dataviz.diagram.Point,
        selected,
        ItemBoundResized = false;
        // Init diagram
        var diagram = $(_this).kendoDiagram($.extend({}, {
            theme: "default",
            shapeDefaults: {
                width: 120,
                height: 80,
                fill: "#8ebc00",
                content: {
                    fontSize: 12
                }
            },
            connectionDefaults: {
                endCap: {
                    type: "ArrowEnd"
                },
                content: {
                    text: "Success",
                    fontSize: 11
                },
                hover: {
                    stroke: { color: "#ff0000" }
                },
                selection: {
                    handles: {
                        fill: { color: "Yellow" },
                        stroke: { color: "#ff0000" }
                    }
                },
                editable: {
                    tools: [{
                        name: "delete"
                    }],
                }
            },
            layout: {
                type: "tree",
                subtype: "right"
            },
            //zoom:.8,
            select: _options.OnDiagramSelect,
            itemRotate: function (e) {
                var rotation = e.item.rotate();
                if (rotation.angle == 0) {
                    this.ItemBoundResized = true;
                }
            },
            remove: _options.OnDiagramRemove,
            dragEnd: OnDragEnd
        })).getKendoDiagram();

        diagram.Reload = function (data) {
            data = data || this.save();
            for (var i = 0; i < data.shapes.length; i++) {
                data.shapes[i].content.text = data.shapes[i].content.text.trim();
            }
            this.load(data);
            if (typeof _options.OnShapesAdded == "function") {
                _options.OnShapesAdded(data.shapes);
            }
        }
        $(_this).kendoDropTarget({
            drop: function (e) {
                var item, pos, transformed;
                console.log(e, "drop");
                if (e.draggable.hint) {
                    item = e.draggable.hint.data("shape");
                    pos = e.draggable.hintOffset;
                    pos = new Point(pos.left, pos.top);
                    var transformed = diagram.documentToModel(pos);
                    item.x = transformed.x;
                    item.y = transformed.y;
                    item.content = { text: e.draggable.hint.data("shapeText") };
                    item.activity = e.draggable.hint.data("activity");
                    item.id = item.activity.Id;
                    console.log("drag", item);
                    diagram.addShape(item);
                    if (typeof _options.OnShapesAdded == "function") {
                        _options.OnShapesAdded([item]);
                    }
                }
            }
        });
        
        function OnDragEnd(e) {
            if (e.connections && e.connections.length>0) {
                var newConnection = e.connections[0];
                if (newConnection.from && typeof newConnection.from.shape != "undefined"
                    && newConnection.to && typeof newConnection.to.shape != "undefined") {
                    var currentConnections = diagram.connections;
                    var count = 0;
                    for (var i = 0; i < currentConnections.length; i++) {
                        if (currentConnections[i].from.shape.id == newConnection.from.shape.id
                            && currentConnections[i].to.shape.id == newConnection.to.shape.id) {
                            console.log(currentConnections[i]);
                            count++;
                        }
                    }
                    if (count > 1) {
                        e.preventDefault();
                    }

                } else {
                    e.preventDefault();
                }
            }
        }

        // Util function for ActivityPropertiesPanelBar
        /* 
         * Return array contain activities on designing workflow,
         * expected selected activity
         * [{Value:value,Label:label}]
         */
        function CurrentAvailableActivitiesValueOptions() {
            var data = diagram.save();
            var selectedItem = selected ? selected[0] : null;
            var result = [];
            //console.log("CurrentAvailableActivitiesValueOptions", selectedItem, data.shapes);
            for (var i = 0; i < data.shapes.length; i++) {
                if (selectedItem && selectedItem instanceof Shape) {
                    if (selectedItem.id != data.shapes[i].activity.Id) {
                        result.push({ Value: data.shapes[i].activity.Id, Label: data.shapes[i].activity.Description });
                    }
                } else {
                    result.push({ Value: data.shapes[i].activity.Id, Label: data.shapes[i].activity.Description });
                }
            }
            return result;
        }

        function SourceActivitiesValueOptions() {
            var data = diagram.save();
            var selectedItem = selected ? selected[0] : null;
            var result = [];
            if (selectedItem && selectedItem instanceof Shape) {
                for (var i = 0; i < data.connections.length; i++) {
                    if (selectedItem.id == data.connections[i].to.shapeId) {
                        var source = diagram.getShapeById(data.connections[i].from.shapeId);
                        if (source)
                            result.push({ Value: source.options.activity.Id, Label: source.options.activity.Description });
                    }
                }
            }
            return result;
        }

        // Diagram events
        
        function OnDiagramRemove(e) {
            //console.log(e);
            if (e.connection && e.connection.to) {
                this.save();
                var DestShape = this.getShapeById(e.connection.to.shape.id);
                if (DestShape) {
                    var DestActivity = DestShape.options.activity;
                    var SrcShapeId = e.connection.from.shape.id;
                    RemoveSourceRequiredOnShape(SrcShapeId, DestActivity);
                    console.log("After remove",DestActivity);

                }
            }
            if (e.shape) {
                if (typeof _options.OnShapeRemoved == "function") {
                    _options.OnShapeRemoved(e.shape);
                }
                
                var data = this.save();
                for (var i = 0; i < data.connections.length; i++) {
                    if (e.shape.id == data.connections[i].from.shapeId) {
                        var DestShape = this.getShapeById(data.connections[i].to.shapeId);
                        if (DestShape) {
                            var DestActivity = DestShape.options.activity;
                            var SrcShapeId = e.shape.id;
                            RemoveSourceRequiredOnShape(SrcShapeId, DestActivity);
                        }
                    }
                }
            }
        }

        function RemoveSourceRequiredOnShape(SrcShapeId, DestActivity) {
            for (var i = 0; i < DestActivity.DesignData.BaseProperties.length; i++) {
                if (DestActivity.DesignData.BaseProperties[i].Name == "ActivityProperties") {
                    for (var j = 0; j < DestActivity.DesignData.BaseProperties[i].items.length; j++) {
                        if (DestActivity.DesignData.BaseProperties[i].items[j].Name == "SourceActivitiesRequired") {
                            console.log("RemoveSourceRequiredOnShape", DestActivity.DesignData.BaseProperties[i].items[j].Value, SrcShapeId);
                            for (var k = 0; k < DestActivity.DesignData.BaseProperties[i].items[j].Value.length; k++) {
                                if (DestActivity.DesignData.BaseProperties[i].items[j].Value[k].Value == SrcShapeId) {
                                    DestActivity.DesignData.BaseProperties[i].items[j].Value.splice(k, 1);
                                }
                            }
                            for (var k = 0; k < DestActivity.DesignData.BaseProperties[i].items[j].ValueOptions.length; k++) {
                                if (DestActivity.DesignData.BaseProperties[i].items[j].ValueOptions[k].Value == SrcShapeId) {
                                    DestActivity.DesignData.BaseProperties[i].items[j].ValueOptions.splice(k, 1);
                                }
                            }
                        }
                    }
                }
            }
            if (typeof DestActivity.BaseProperties!="undefined")
            for (var i = 0; i < DestActivity.BaseProperties.length; i++) {
                if (DestActivity.BaseProperties[i].Name == "ActivityProperties") {
                    $.each(DestActivity.BaseProperties[i].data, function (i) {
                        if (i == "SourceActivitiesRequired") {
                            var value = this;
                            for (var k = 0; k < value.length; k++) {
                                if (value[k].Value == SrcShapeId) {
                                    this.splice(k, 1);
                                }
                            }
                        }
                    });
                }
            }
            if (typeof DestActivity.SourceActivitiesRequired != "undefined")
            for (var k = 0; k < DestActivity.SourceActivitiesRequired.length; k++) {
                if (DestActivity.SourceActivitiesRequired[k] == SrcShapeId) {
                    DestActivity.SourceActivitiesRequired.splice(k, 1);
                }
            }
        }

        function UpdateShapeCanvasProperties(canvasProperties) {
            var elements = selected || [],
                                    
                                    options = {
                                        fill: null,
                                        stroke: {
                                            color: null,
                                            width: 0
                                        }
                                    },
                                    bounds = new Rect(
                                        canvasProperties.x,
                                        canvasProperties.y,
                                        canvasProperties.width,
                                        canvasProperties.height
                                    ),
                                    element;

            element = elements[0];
            if (element instanceof Shape) {
                options.fill = element.options.fill;
                console.log(element);
                options.content = element.options.content;
                options.content.text = options.content.text.trim();
                console.log(options);
                element.redraw(options);
                element.bounds(bounds);
                diagram.ItemBoundResized = true;
            }
        }

        function UpdateLinkProperties(linkProperties) {
            console.log("UpdateLinkProperties", linkProperties);
            var elements = selected || [], element;
            if (selected
                && typeof linkProperties != "undefined" && linkProperties
                && typeof linkProperties["FiredOnState"] != "undefined") {
                element = elements[0];
                if (element instanceof Connection)
                {
                    element.options.activityLink = $.extend(element.options.activityLink, linkProperties);                    
                    var FiredOnState = linkProperties["FiredOnState"];
                    var Text = [];
                    for (var i = 0; i < ActivityStatus.length; i++) {
                        if (ActivityStatus[i].Value == FiredOnState) {
                            Text.push(ActivityStatus[i].Label);
                        }
                    }
                    element.redraw({ content: { text: String(Text) } });
                }
            }
        }

        function CheckShapeResized() {
            if (typeof diagram.ItemBoundResized != "undefined" && diagram.ItemBoundResized) {
                diagram.Reload();
                diagram.ItemBoundResized = false;
            }
        }

        function ShapeById(id)
        {
            for (var i = 0; i < diagram.shapes.length; i++)
            {
                if (diagram.shapes[i].id == id)
                {
                    return diagram.shapes[i];
                }
            }
            return null;
        }
        return {
            Options: _options,
            Designer: _this,
            diagram: diagram,
            CurrentAvailableActivitiesValueOptions: CurrentAvailableActivitiesValueOptions,
            SourceActivitiesValueOptions: SourceActivitiesValueOptions,
            UpdateShapeCanvasProperties: UpdateShapeCanvasProperties,
            UpdateLinkProperties: UpdateLinkProperties,
            CheckShapeResized: CheckShapeResized,
            Selected: function (mselected) {
                if (typeof mselected == "undefined") return selected || [];
                selected = mselected;                
                return selected;
            },
            Select: function (mselected)
            {
                var shapeById = {};
                for (var i = 0; i < diagram.shapes.length; i++)
                {
                    shapeById[diagram.shapes[i].id] = diagram.shapes[i];
                }
                if (typeof mselected == "object" && typeof mselected.length != "undefined")
                {
                    for (var i = 0; i < mselected.length; i++)
                    {
                        if (typeof mselected[i] == "object")
                        {
                            diagram.select(mselected[i]);
                        } else if (typeof mselected[i] == "string" && typeof shapeById[mselected[i]] == "object")
                        {
                            diagram.select(shapeById[mselected[i]]);
                        }
                    }
                } else if (typeof mselected == "string" && typeof shapeById[mselected] == "object")
                {
                    diagram.select(shapeById[mselected]);
                }
            },
            GetData: function () {
                return diagram.save();
            }
        }
    }

    /* Define ActivityLinkData: Data structure for an activity link
    */
    var ActivityLinkData = function (o) {
        o = o || {};
        var activityLink = $.extend({}, o);


        var RoleMap = {
            numeric: "numerictextbox",
            text: "text",
            select: "dropdownlist",
            multiple: "multiselect",
            checkbox: "switch"
        };
        var GenerateBaseProperties = [
                    {
                        Group: {
                            Name: "activityLinkProperties",
                            Description: "Link properties",
                            Roles: "link properties",
                            Order: 1,
                            Expanded: true,
                            Selected: true
                        },
                        Name: "FiredOnState",
                        Label: "Fired On",
                        Description: "This link will be fired when the source activity's status was changed to FiredOnEvent's value",
                        Type: "select",
                        Classes: "",
                        Value: 3,
                        ValueOptions: ActivityStatus
                    }
        ];
        activityLink.DesignData = {
            Properties: []
        };
        var Properties = activityLink.DesignData.Properties;
        Properties = $.merge(GenerateBaseProperties, Properties);
        for (var i = 0; i < Properties.length; i++) {
            Properties[i].Role = RoleMap[Properties[i].Type];
        }
        activityLink.DesignData.Properties = Utils.Grouping(Properties, { field: "Group.Name", dir: "asc", order: "Order" });

        activityLink.serialize = function () {
            return JSON.stringify(this);
        }
        return activityLink;
    }

    return {
        New: WorkflowDesigner,
        ActivityLinkData: ActivityLinkData
    };
});