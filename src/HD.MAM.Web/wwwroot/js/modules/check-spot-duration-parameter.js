define(['jquery', 'knockout'], function ($, ko) {

    var TimeBand = function (id, name) {
        this.id = id;
        this.name = name;
    };
    var TimeBandSlice = function (id, name) {
        this.id = id;
        this.name = name;
    };
    function GetTimeBands (channelId) {
        var _this = viewModel;
        $.ajax({
            url: "Manager/TimeBand/GetAllTimeBandByChannelId",
            data: { channelId: channelId },
            success: function (response) {
                if (typeof response == 'object') {
                    $.each(response, function (i, v) {
                        _this.timeBandSelects.push(new TimeBand(v.Id, v.Name));
                    })
                }
            }
        });
    };
    function GetTimeBandSlices(timeBandId) {
        var _this = viewModel;
        $.ajax({
            url: "Manager/TimeBand/GetAllTimeBandSliceByTimeBandId",
            data: { timeBandId: timeBandId },
            success: function (response) {
                if (typeof response == 'object') {
                    var data = response.Data;
                    $.each(data, function (i, v) {
                        _this.timeBandSliceSelects.push(new TimeBandSlice(v.Id, v.Name));
                    })
                }
            }
        });
    }
    var viewModel = {
        channelId: ko.observable(),
        timeBandId: ko.observable(),
        onChannelSelectChange: function (_, e) {
            var channelId = this.channelId();
            this.timeBandSelects([]); // clear
            GetTimeBands(channelId);
        },
        onTimeBandSelectChange: function (_, e) {
            var _this = this;
            var timeBandId = _this.timeBandId();
            _this.timeBandSliceSelects([]); // clear
            if (timeBandId)
                GetTimeBandSlices(timeBandId);

        },
        timeBandSelects: ko.observableArray(),
        timeBandSliceSelects: ko.observableArray(),
    }

    return viewModel;
});