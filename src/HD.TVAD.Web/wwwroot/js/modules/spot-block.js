define(['module/manager'], function (manager) {

       var spotBlock = {
            configs: {
            },
            init: function (configs) {
            	var makeGrid = manager.common.makeGrid;
            	makeGrid.init(configs);
            	console.log("This in spotBlock.init: ", this);
            },
        }
    return {
        init: spotBlock.init,
    }
});
