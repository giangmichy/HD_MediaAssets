define(['jquery', 'knockout'], function ($, ko) {


	ko.components.register('search-component', {
		viewModel: { require: 'component/search-component' },
		template: { require: 'text!component/search-component.html' }
	});

	var search = {
		configs: {
			filter: function (filterText) {
			},
			items: [],
		},
		init: function (configs) {
			var _this = search;
			$.extend(_this.configs, configs);
			var searchViewModel = {
				fn_filter: _this.configs.filter,
				items: _this.configs.items
			};
			ko.applyBindings( searchViewModel, $(".flextable-item.flextable-primary")[0]);
		},

	}
	return {
		init: search.init,
	}
});
