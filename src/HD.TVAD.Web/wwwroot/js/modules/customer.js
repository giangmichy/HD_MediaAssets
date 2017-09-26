define(['module/manager'], function (manager) {

	var customer = {
		configs: {
		},
		init: function (configs) {
			var makeTree = manager.common.makeTreeList;
			makeTree.init(configs);
		},
	}
	return {
		init: customer.init,
	}
});
