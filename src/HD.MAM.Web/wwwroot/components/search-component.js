define(['knockout'], function (ko) {

	function SearchViewModel(params) {
		var _this = this;
		this._fn_filter = params.function;
		this.items = ko.observableArray(params.items);
		this.filterText = ko.observable("");
		this.onFilterTextKeyUp = function (d, e) {
			var _this = this;
			if (e.keyCode == 13) {
				_this._fn_filter(_this.filterText());
				return false; // ignore default event
			}
			return false;
		};
		this.onFilterTextBlur = function (d, e) {
			var _this = this;
			//	search.configs.filter(_this.filterText());
			return false; // ignore default event
		};
		this.onSearchBtnClick = function () {
			var _this = this;
			_this._fn_filter(_this.filterText());
			return false; // ignore default event
		};
		this.onClearFilterClick = function (d, e) {
			var _this = this;
			_this.filterText("");
			_this._fn_filter(_this.filterText());
		};
	}

	return SearchViewModel;

});