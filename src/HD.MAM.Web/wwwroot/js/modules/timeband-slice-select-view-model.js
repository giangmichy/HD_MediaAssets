define(['jquery', 'knockout', 'module/timeband-slice'], function ($, ko, timebandSliceModule) {
	var TimeBandSlice = function (id, name) {
		this.id = id;
		this.name = name;
	};
	var viewModel = {
		timeBandId: ko.observable(),
		timeBandSliceSelects: ko.observableArray(),
		selectedtimeBandSlices: ko.observableArray(),
		onTimeBandSelectChange: function (_, e) {
			var _this = this;
			var timeBandId = _this.timeBandId();
			_this.timeBandSliceSelects([]); // clear
			if (timeBandId) {
				var data = timebandSliceModule.listByTimeBandId(timeBandId);
				$.each(data, function (i, v) {
					_this.timeBandSliceSelects.push(new TimeBandSlice(v.Id, v.Name));
				})
			}

		},
    }

    return viewModel;
});