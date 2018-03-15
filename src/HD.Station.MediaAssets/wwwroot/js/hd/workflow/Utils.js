define(function () {
    function getObjectFieldValue(o, field) {
        var fields = field.split(".");
        var value = o[fields[0]];
        var valueObject = null;
        if (typeof value != "undefined")
            for (var j = 1; j < fields.length; j++) {
                valueObject = value;
                value = value[fields[j]];
                if (typeof value == "undefined") break;
            }
        return value;
    }
    function groupingData(data, group, itemOrder) {
        var result = {};
        var keys = [];
        var field = typeof group == "object" ? (typeof group.field != "undefined" ? group.field : "group") : group;
        var dir = typeof group == "object" && typeof group.dir != "undefined" ? group.dir : "";
        var order = typeof group == "object" && typeof group.order != "undefined" ? group.order : "";
        var orderType = typeof group == "object" && typeof group.orderType != "undefined" ? group.orderType : "";
        for (var i = 0; i < data.length; i++) {
            var fields = field.split(".");
            var value = data[i][fields[0]];
            var valueObject = null;
            if (typeof value != "undefined")
                for (var j = 1; j < fields.length; j++) {
                    valueObject = value;
                    value = value[fields[j]];
                    if (typeof value == "undefined") break;
                }
            if (order && !orderType) {
                if (!isNaN(valueObject[order])) {
                    orderType = "numeric";
                } else {
                    orderType = "string";
                }
            }
            if (typeof value != "undefined" && typeof value != "object" && typeof value != "function" && value !== null) {
                if (typeof result[value] == "undefined") {
                    result[value] = {
                        Name: value,
                        groupObject: valueObject,
                        items: []
                    };
                }
                result[value].items.push(data[i]);
            }
        }
        var arr = [];
        $.each(result, function (i) {
            var that = this;
            if (typeof itemOrder == "object" && typeof itemOrder.order=="string") {
                var idir = typeof itemOrder.dir != "undefined" ? itemOrder.dir : "asc";
                that.items.sort(function (a, b) {
                    var av = getObjectFieldValue(a, itemOrder.order);
                    var bv = getObjectFieldValue(b, itemOrder.order);
                    if (typeof av != "undefined" && typeof bv != "undefined")
                        return dir = "asc" ?
                            av.toString().localeCompare(bv.toString())
                            : bv.toString().localeCompare(av.toString())
                    ;
                    return 0;
                });
            }
            arr.push(that);
        });

        if (dir)
            if (order ) {
                if (orderType == "string") {
                    arr.sort(function (a, b) {
                        var av = getObjectFieldValue(a["groupObject"], order);
                        var bv = getObjectFieldValue(b["groupObject"], order);
                        if (typeof av != "undefined" && typeof bv != "undefined")
                        return dir = "asc" ?
                            av.toString().localeCompare(bv.toString())
                            : bv.toString().localeCompare(av.toString())
                        ;
                        return dir = "asc" ? a.Name.localeCompare(b.Name) : b.Name.localeCompare(a.Name);
                    });
                } else {
                    arr.sort(function (a, b) {
                        return dir = "asc"
                            ? b["groupObject"][order] < a["groupObject"][order]
                            : a["groupObject"][order] > b["groupObject"][order]
                        ;
                    });
                }
            } else {
                arr.sort(function (a, b) {
                    return dir = "asc" ? a.Name.localeCompare(b.Name) : b.Name.localeCompare(a.Name);
                });
            }

        return arr;
    }

    return {
        Grouping: groupingData
    };
});