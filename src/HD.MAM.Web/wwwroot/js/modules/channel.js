define(['module/make-tree-list', 'module/search-component-module'], function (makeTreeList, search) {

	var channel = {
		configs: {
			filter: function (filterText) {
			}
		},
		init: function (configs) {
			var _this = channel;
			$.extend(_this.configs, configs);
			makeTreeList.init(_this.configs);
			search.init(_this.configs);
		},
		
	}
	return {
		init: channel.init,
	}
});
