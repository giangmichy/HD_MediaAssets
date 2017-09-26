define(['module/manager'], function (manager) {

       var timeBandPrice = {
            configs: {
            },
            init: function (configs) {
            	var makeGrid = manager.common.makeGrid;
            	makeGrid.init(configs);
            },
        }
    return {
    	init: timeBandPrice.init,
    }
});
