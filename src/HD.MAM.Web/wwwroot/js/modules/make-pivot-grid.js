define(['jquery', 'kendo.all.min'], function ($) {
	var module = {
		configs: {
			pivotId: 'pivotgrid',
			columns: [],
			data: [],
			rows: [],
			cube: {
				measures: {}
			},
			measures: {},
			model: {}
		},
		init: function (configs) {
			var _this = module;
			_this.configs = $.extend(true, {}, _this.configs, configs);

		},
		makePivot: function (data) {
			var _this = module;
			$("#"+ _this.configs.pivotId).kendoPivotGrid({
				//filterable: true,
				sortable: true,
				reorderable: false,
				height: 770,
				columnWidth: 100,
				dataSource: {
					data: data,
					schema: {
						model: {
						},
						cube: {
							dimensions: {
							},
							measures: _this.configs.cube.measures
						}
					},
					columns: _this.configs.columns,
					rows: _this.configs.rows,
					measures: _this.configs.measures
				}
			})
		},

		GetDataPivotGrid: function (url, data) {
			var _this = module;
			var form = $("#search-form");
			$.validator.unobtrusive.parse(form);
			if (form.valid()) {
				$.ajax({
					url: url,
					type: 'get',
					dataType: 'json',
					data: data,
					success: function (response) {
						console.log(response);
						if (typeof response == 'object') {
							var data = response;
							_this.makePivot(data);
						}
						else
							if (typeof response == 'number')
								if (response == 0)
									alert("No spot booking!");
								else alert("Unknow error!");
					},
					error: function (e) {
						alert('error loading!');
					}
				});
			}
		},
	};
	return {
		init: module.init,
		GetData: module.GetDataPivotGrid
	}
});