const detailing_kpi_brands_filter = {
    label: "Brands",
    type: "select",
    multiple: true,
    alloption: true,
    alltext: "All Brands",
    required: false,
    options: getBrandOptions
}
const detailing_kpi_brands_filter1 = {
    label: "Brands",
    type: "select",
    multiple: false,
    alloption: true,
    alltext: "All Brands",
    required: false,
    options: getBrandOptions
}
const detailing_kpi_speciality_filter = {
    label: "Speciality",
    type: "select",
    multiple: true,
    alloption: true,
    alltext: "All Specialities",
    required: false,
    options: getSpecialityOptions
}
const detailing_kpi_speciality_filter1 = {
    label: "Speciality",
    type: "select",
    multiple: false,
    alloption: true,
    alltext: "All Specialities",
    required: false,
    options: getSpecialityOptions
}
const detailing_kpi_category_filter = {
    label: "Categories",
    type: "select",
    multiple: true,
    alloption: true,
    alltext: "All Categories",
    required: false,
    options: getCategoryOptions
}
const detailing_kpi_class_filter = {
    label: "Class",
    type: "select",
    multiple: true,
    alloption: true,
    alltext: "All Classes",
    required: false,
    options: getClassOptions
}
const detailing_kpi_therapeutics_filter = {
    label: "Therapeutics",
    type: "select",
    multiple: true,
    alloption: true,
    alltext: "All Classes",
    required: false,
    options: getGroupsOptions
}
const detailing_kpi_therapeutics_filter1 = {
    label: "Therapeutics",
    type: "select",
    multiple: true,
    alloption: true,
    alltext: "All Classes",
    required: false,
    options: getGroupsOptions
}
const detailing_kpi_product_filter = {
    label: "Products",
    type: "select",
    multiple: true,
    alloption: true,
    alltext: "All Products",
    required: false,
    max: 10,
    options: getProductOptions
}
const detailing_kpi_product_filter1 = {
    label: "Products",
    type: "select",
    multiple: false,
    alloption: true,
    alltext: "All Products",
    required: false,
    max: 10,
    options: getProductOptions
}

const detailing_kpi_widgets = {
    brand_detailed: {
        label: "Brand Detailed",
        views: {
            brandwise: {
                label: "Brand Wise",
                widgetName: "Priority Brand Wise visited",
                allowed_charts: ['table', 'column', 'barcolumn'],
                default_chart: 'barcolumn',
                //allowed_charts: ['barcolumn'],
                //default_chart: 'barcolumn',
                filters: {
                    brands: detailing_kpi_brands_filter,
                }
            },
            brand_speciality: {
                widgetName: "Brand and Speciality wise",
                label: "Brand Speciality Wise",
                allowed_charts: ['linecolumn', 'table', 'column', 'barcolumn'],
                default_chart: 'barcolumn',
                filters: {
                    brands: detailing_kpi_brands_filter1,
                    speciality: detailing_kpi_speciality_filter,
                }
            },
            brand_category: {
                widgetName: "Brand and Category Wise",
                label: "Brand Category Wise",
                allowed_charts: ['linecolumn', 'table', 'column', 'barcolumn'],
                default_chart: 'barcolumn',
                filters: {
                    brands: detailing_kpi_brands_filter1,
                    category: detailing_kpi_category_filter,
                }
            },
            brand_class: {
                widgetName: "Brand and Class Wise",
                label: "Brand Class Wise",
                allowed_charts: ['linecolumn', 'table', 'column', 'barcolumn'],
                default_chart: 'barcolumn',
                filters: {
                    brands: detailing_kpi_brands_filter,
                    class: detailing_kpi_class_filter,
                }
            },
            brand_product: {
                widgetName: "Brand and Product Wise",
                label: "Brand Product Wise",
                allowed_charts: ['linecolumn', 'table', 'column', 'barcolumn'],
                default_chart: 'barcolumn',
                filters: {
                    brands: detailing_kpi_brands_filter,
                    product: detailing_kpi_product_filter,
                }
            },

        }
    },
    speciality_detailed: {
        label: "Speciality Detailed",
        views: {
            specialitywise: {
                label: "Speciality Wise",
                widgetName: "Priority Brand Wise visited",
                allowed_charts: ['column', 'table'],
                default_chart: 'column',
                filters: {
                    speciality: detailing_kpi_speciality_filter,
                }
            },
            speciality_category: {
                widgetName: "Brand wise Potential & Yield",
                label: "Speciality Category Wise",
                allowed_charts: ['column', 'line', 'area', 'table'],
                default_chart: 'column',
                filters: {
                    speciality: detailing_kpi_speciality_filter1,
                    category: detailing_kpi_category_filter,
                }
            },
            speciality_class: {
                widgetName: "Brand wise Potential & Yields",
                label: "Speciality Class Wise",
                allowed_charts: ['column', 'line', 'area', 'table'],
                default_chart: 'column',
                filters: {
                    speciality: detailing_kpi_speciality_filter1,
                    class: detailing_kpi_class_filter,
                }
            },

        }
    },
    therapeutics_detailed: {
        label: "Therapeutics Detailed",
        views: {
            therapeuticswise: {
                label: "Therapeutics Wise",
                widgetName: "Priority Brand Wise visited",
                allowed_charts: ['linecolumn', 'table'],
                default_chart: 'linecolumn',
                filters: {
                    groups: detailing_kpi_therapeutics_filter,
                }
            },
            therapeutics_speciality: {
                widgetName: "Brand wise Potential & Yield",
                label: "Therapeutics Speciality Wise",
                allowed_charts: ['column', 'line', 'area', 'table'],
                default_chart: 'column',
                filters: {
                    groups: detailing_kpi_therapeutics_filter1,
                    speciality: detailing_kpi_speciality_filter,
                }
            },
            therapeutics_category: {
                widgetName: "Brand wise Potential & Yield",
                label: "Therapeutics Category Wise",
                allowed_charts: ['column', 'line', 'area', 'table'],
                default_chart: 'column',
                filters: {
                    groups: detailing_kpi_therapeutics_filter1,
                    category: detailing_kpi_category_filter,
                }
            },
            therapeutics_class: {
                widgetName: "Brand wise Potential & Yields",
                label: "Therapeutics Class Wise",
                allowed_charts: ['column', 'line', 'area', 'table'],
                default_chart: 'column',
                filters: {
                    therapeutics: detailing_kpi_therapeutics_filter,
                    class: detailing_kpi_class_filter,
                }
            },

        }
    },
    product_detailed: {
        label: "Product Detailed",
        views: {
            productwise: {
                label: "Product Wise",
                widgetName: "Priority Brand Wise visited",
                allowed_charts: ['column', 'line', 'area', 'table'],
                default_chart: 'column',
                filters: {
                    product: detailing_kpi_product_filter,
                }
            },
            product_speciality: {
                widgetName: "Brand wise Potential & Yields",
                label: "Product Speciality Wise",
                allowed_charts: ['column', 'line', 'area', 'table'],
                default_chart: 'column',
                filters: {
                    product: detailing_kpi_product_filter1,
                    speciality: detailing_kpi_speciality_filter,
                }
            },
            product_category: {
                widgetName: "Brand wise Potential & Yields",
                label: "Product Catgory Wise",
                allowed_charts: ['column', 'line', 'area', 'table'],
                default_chart: 'column',
                filters: {
                    product: detailing_kpi_product_filter1,
                    category: detailing_kpi_category_filter,
                }
            },
            product_class: {
                widgetName: "Brand wise Potential & Yields",
                label: "Product Class Wise",
                allowed_charts: ['column', 'line', 'area', 'table'],
                default_chart: 'column',
                filters: {
                    product: detailing_kpi_product_filter1,
                    class: detailing_kpi_class_filter,
                }
            },
        }
    },
    brand_matrix: {
        label: "Brand Matrix",
        views: {
            product_wise: {
                label: "Tagged Product Wise",
                widgetName: "Tagged Product Wise",
                allowed_charts: ['barline', 'table'],
                default_chart: 'barline',
                filters: {
                    product: detailing_kpi_product_filter,
                }
            },
            product_speciality: {
                widgetName: "Product - Speciality Wise",
                label: "Product Speciality Wise",
                allowed_charts: ['barline', 'table'],
                default_chart: 'barline',
                filters: {
                    product: detailing_kpi_product_filter1,
                    speciality: detailing_kpi_speciality_filter,
                }
            },
            product_category: {
                widgetName: "Product Catgory Wise",
                label: "Product Catgory Wise",
                allowed_charts: ['barline', 'table'],
                default_chart: 'barline',
                filters: {
                    product: detailing_kpi_product_filter1,
                    category: detailing_kpi_category_filter,
                }
            },
            product_class: {
                widgetName: "Product Class Wise",
                label: "Product Class Wise",
                allowed_charts: ['barline', 'table'],
                default_chart: 'barline',
                filters: {
                    product: detailing_kpi_product_filter1,
                    class: detailing_kpi_class_filter,
                }
            },
        }
    },
    ratings: {
        label: "Ratings",
        views: {
            brandwise: {
                label: "Brand Wise",
                widgetName: "Priority Brand Wise visited",
                allowed_charts: ['barcolumn', 'table'],
                default_chart: 'barcolumn',
                filters: {
                    brands: detailing_kpi_brands_filter,
                }
            },
            brand_speciality: {
                widgetName: "Brand wise Potential & Yield",
                label: "Brand Speciality Wise",
                allowed_charts: ['barcolumn', 'table'],
                default_chart: 'barcolumn',
                filters: {
                    brands: detailing_kpi_brands_filter1,
                    speciality: detailing_kpi_speciality_filter,
                }
            },
            brand_category: {
                widgetName: "Brand wise Potential & Yield",
                label: "Brand Category Wise",
                allowed_charts: ['barcolumn', 'table'],
                default_chart: 'barcolumn',
                filters: {
                    brands: detailing_kpi_brands_filter1,
                    category: detailing_kpi_category_filter,
                }
            },
            brand_class: {
                widgetName: "Brand wise Potential & Yields",
                label: "Brand Class Wise",
                allowed_charts: ['barcolumn', 'table'],
                default_chart: 'barcolumn',
                filters: {
                    brands: detailing_kpi_brands_filter1,
                    class: detailing_kpi_class_filter,
                }
            },
        }
    },
    at_a_glance: {
        label: "At A Glance",
        views: {
            product_wise: {
                label: "Product Wise",
                widgetName: "Product Wise",
                allowed_charts: ['line', 'column', 'table'],
                default_chart: 'line',
                filters: {
                    product: detailing_kpi_product_filter,
                }
            },
            brandwise: {
                label: "Brand Wise",
                widgetName: "Brand Wise at a glance",
                allowed_charts: ['line', 'column', 'table'],
                default_chart: 'line',
                filters: {
                    brands: detailing_kpi_brands_filter,
                }
            },
            specialitywise: {
                widgetName: "Speciality Wise",
                label: "Speciality Wise at a Glance",
                allowed_charts: ['column', 'line', 'table'],
                default_chart: 'line',
                filters: {
                    speciality: detailing_kpi_speciality_filter,
                }
            },
            categorywise: {
                widgetName: "Category Wise",
                label: "Category Wise at a glance",
                allowed_charts: ['column', 'line', 'table'],
                default_chart: 'line',
                filters: {
                    category: detailing_kpi_category_filter,
                }
            },
            classwise: {
                widgetName: "Class Wise",
                label: " Class Wise at a glance",
                allowed_charts: ['column', 'line', 'table'],
                default_chart: 'line',
                filters: {
                    class: detailing_kpi_class_filter,
                }
            },
        }
    },
    slide_wise: {
        label: "Slide Wise",
        views: {
            brand_slide: {
                label: "Brand Slide Wise",
                widgetName: "Brand Slide Wise",
                allowed_charts: ['column', 'line', 'barcolumn', 'table'],
                default_chart: 'barcolumn',
                filters: {
                    brands: detailing_kpi_brands_filter1,
                }
            },
            speciality_slide: {
                label: "Speciality Slide Wise",
                widgetName: "Speciality Slide Wise",
                allowed_charts: ['column', 'line', 'barcolumn', 'table'],
                default_chart: 'barcolumn',
                filters: {
                    brands: detailing_kpi_brands_filter1,
                    speciality: detailing_kpi_speciality_filter1,
                }
            },
        }
    },
}
function MarketingKpiLineColumnChartOptions(data, params) {

    if (typeof params != "undefined" && params.measureby == 'doctor_business') {
        data.series[0]['type'] = 'column';
        data.series[1]['type'] = 'column';
        data.series[2]['type'] = 'column';
        data.series[3]['type'] = 'line';
        var options = {
            series: data.series,
            chart: {
                zoom: {
                    enabled: false
                },
                toolbar: {
                    show: false,
                },
                events: events,
                type: 'line',
            },
            plotOptions: {
                bar: {
                    horizontal: false,
                    columnWidth: '55%',
                    endingShape: 'rounded'
                },
            },
            dataLabels: {
                enabled: true,
                formatter: function (val, opts) {
                    if (opts.seriesIndex == 3)
                        return val + "%"
                    else
                        return val
                },
            },
            stroke: {
                show: true,
                width: [1, 1, 1, 4],
            },
            xaxis: {
                categories: data.labels,

                title: {
                    text: data.view_by_title,

                },
            },
            yaxis: [
                {
                    seriesName: data.series[0].name,
                    labels: {
                        style: {
                            colors: Apex.colors[0],
                        }
                    },
                    title: {
                        text: data.measure_by_title,
                        style: {
                            color: Apex.colors[0],
                        }
                    },
                    tooltip: {
                        enabled: false
                    }
                },
                {
                    show: false,
                    seriesName: data.series[0].name,
                },
                {
                    seriesName: data.series[2].name,
                    labels: {
                        style: {
                            colors: Apex.colors[2],
                        }
                    },
                    title: {
                        text: data.series[2].name,
                        style: {
                            color: Apex.colors[2],
                        }
                    },
                    tooltip: {
                        enabled: false
                    }
                },
                {
                    min: 0,
                    tickAmount: 4,
                    max: 100,
                    seriesName: data.series[3].name,
                    opposite: true,
                    labels: {
                        style: {
                            colors: Apex.colors[3],
                        }
                    },
                    title: {
                        text: data.series[3].name,
                        style: {
                            color: Apex.colors[3],
                        }
                    },
                },
            ],
            tooltip: {
                enabled: true,
                intersect: false,
            },
        };
    } else if (typeof params != "undefined" && params.measureby == 'sample_issued') {
        data.series[0]['type'] = 'column';
        data.series[1]['type'] = 'line';
        data.series[2]['type'] = 'column';
        data.series[3]['type'] = 'line';
        var options = {
            series: data.series,
            chart: {
                zoom: {
                    enabled: false
                },
                toolbar: {
                    show: false,
                },
                events: events,
                type: 'line',
            },
            plotOptions: {
                bar: {
                    horizontal: false,
                    columnWidth: '55%',
                    endingShape: 'rounded'
                },
            },
            dataLabels: {
                enabled: true,
            },
            stroke: {
                show: true,
                width: [1, 4, 1, 4],
            },
            xaxis: {
                categories: data.labels,

                title: {
                    text: data.view_by_title,

                },
            },
            yaxis: [
                {
                    seriesName: data.series[0].name,
                    labels: {
                        style: {
                            colors: Apex.colors[0],
                        }
                    },
                    title: {
                        text: 'Quantity',
                        style: {
                            color: Apex.colors[0],
                        }
                    },
                    tooltip: {
                        enabled: false
                    }
                },
                {
                    opposite: true,
                    seriesName: data.series[1].name,
                    labels: {
                        style: {
                            colors: Apex.colors[1],
                        }
                    },
                    title: {
                        text: 'Value',
                        style: {
                            color: Apex.colors[1],
                        }
                    },
                    tooltip: {
                        enabled: false
                    }
                },
                {
                    show: false,
                    seriesName: data.series[0].name,
                },
                {
                    show: false,
                    seriesName: data.series[1].name,
                },
            ],
            tooltip: {
                enabled: true,
                intersect: false,
            },
        };
    }
    //else if (typeof params != "undefined" && params.measureby == 'digital_detailing') {
    else if (typeof params != "undefined" && params.measureby == 'brand_detailed') {
        //data.series[0]['type'] = 'column';
        //data.series[1]['type'] = 'line';
        //var options = {
        //    series: data.series,
        //    chart: {
        //        zoom: {
        //            enabled: false
        //        },
        //        toolbar: {
        //            show: false,
        //        },
        //        events: events,
        //        type: 'line',
        //    },
        //    plotOptions: {
        //        bar: {
        //            horizontal: false,
        //            columnWidth: '55%',
        //            endingShape: 'rounded'
        //        },
        //    },
        //    dataLabels: {
        //        enabled: true,
        //        formatter: function (val, opts) {
        //            if (opts.seriesIndex == 2)
        //                return val + "%"
        //            else
        //                return val
        //        },
        //    },
        //    stroke: {
        //        show: true,
        //        width: [1, 4],
        //    },
        //    xaxis: {
        //        categories: data.labels,
        //        title: {
        //            text: data.view_by_title
        //        },
        //    },
        //    yaxis: [
        //        {
        //            seriesName: data.series[0].name,
        //            labels: {
        //                style: {
        //                    colors: Apex.colors[0],
        //                }
        //            },
        //            title: {
        //                text: data.series[0].name,
        //                style: {
        //                    color: Apex.colors[0],
        //                }
        //            },
        //            tooltip: {
        //                enabled: false
        //            }
        //        },
        //        {
        //            opposite: true,
        //            seriesName: data.series[1].name,
        //            labels: {
        //                style: {
        //                    colors: Apex.colors[1],
        //                }
        //            },
        //            title: {
        //                text: data.series[1].name,
        //                style: {
        //                    color: Apex.colors[1],
        //                }
        //            },
        //            tooltip: {
        //                enabled: false
        //            }
        //        },

        //    ],
        //    tooltip: {
        //        enabled: true,
        //        intersect: false,
        //    },
        //};
        data.series[0]['type'] = 'column'; // First series as column
        data.series[1]['type'] = 'line';   // Second series as line

        var options = {
            series: data.series, // Chart data
            chart: {
                zoom: {
                    enabled: false, // Disable zoom
                },
                toolbar: {
                    show: false, // Disable toolbar
                },
                events: events, // Custom events
                type: 'line', // Default chart type
            },
            plotOptions: {
                bar: {
                    horizontal: false, // Vertical columns
                    columnWidth: '50%', // Adjust column width
                    endingShape: 'rounded', // Rounded column edges
                },
            },
            dataLabels: {
                enabled: true, // Enable data labels
                formatter: function (val, opts) {
                    if (opts.seriesIndex === 1) // For line series
                        return val + "%";
                    return val; // For column series
                },
            },
            stroke: {
                show: true,
                width: [1, 4], // Line thickness
                colors: ['#007bff', '#28a745'], // Custom colors for strokes
            },
            xaxis: {
                categories: data.labels, // Categories for the x-axis
                title: {
                    text: data.view_by_title, // X-axis title
                    style: {
                        fontSize: '12px',
                        fontWeight: 'bold',
                    },
                },
            },
            yaxis: [
                {
                    seriesName: data.series[0].name, // First y-axis (for column)
                    labels: {
                        style: {
                            colors: ['#007bff'], // Label color
                        },
                    },
                    title: {
                        text: data.series[0].name, // Title for the first y-axis
                        style: {
                            color: '#007bff',
                            fontWeight: 'bold',
                        },
                    },
                    tooltip: {
                        enabled: false,
                    },
                },
                {
                    opposite: true, // Display on the opposite side
                    seriesName: data.series[1].name, // Second y-axis (for line)
                    labels: {
                        style: {
                            colors: ['#28a745'], // Label color
                        },
                    },
                    title: {
                        text: data.series[1].name, // Title for the second y-axis
                        style: {
                            color: '#28a745',
                            fontWeight: 'bold',
                        },
                    },
                    tooltip: {
                        enabled: false,
                    },
                },
            ],
            tooltip: {
                enabled: true, // Enable tooltips
                shared: true, // Share tooltips between series
                intersect: false, // Allow hovering over multiple points
            },
            colors: ['#007bff', '#28a745'], // Colors for columns and lines
            legend: {
                position: 'top', // Position legend at the top
                horizontalAlign: 'center', // Center the legend
            },
            grid: {
                show: true, // Display grid lines
                borderColor: '#e0e0e0', // Grid line color
                strokeDashArray: 4, // Dashed grid lines
            },
        };

    }
    else {
        data.series[0]['type'] = 'column';
        data.series[1]['type'] = 'column';
        data.series[2]['type'] = 'line';
        var options = {
            series: data.series,
            chart: {
                zoom: {
                    enabled: false
                },
                toolbar: {
                    show: false,
                },
                events: events,
                type: 'line',
            },
            plotOptions: {
                bar: {
                    horizontal: false,
                    columnWidth: '55%',
                    endingShape: 'rounded'
                },
            },
            dataLabels: {
                enabled: true,
                formatter: function (val, opts) {
                    if (opts.seriesIndex == 2)
                        return val + "%"
                    else
                        return val
                },
            },
            stroke: {
                show: true,
                width: [1, 1, 4],
            },
            xaxis: {
                categories: data.labels,
                title: {
                    text: data.view_by_title
                },
            },
            yaxis: [
                {
                    seriesName: data.series[0].name,
                    labels: {
                        style: {
                            colors: Apex.colors[0],
                        }
                    },
                    title: {
                        text: data.measure_by_title,
                        style: {
                            color: Apex.colors[0],
                        }
                    },
                    tooltip: {
                        enabled: false
                    }
                },
                {
                    show: false,
                    seriesName: data.series[0].name,
                },
                {
                    min: 0,
                    tickAmount: 4,
                    max: 100,
                    seriesName: data.series[2].name,
                    opposite: true,
                    labels: {
                        style: {
                            colors: Apex.colors[2],
                        }
                    },
                    title: {
                        text: data.series[2].name,
                        style: {
                            color: Apex.colors[2],
                        }
                    },
                },
            ],
            tooltip: {
                enabled: true,
                intersect: false,
            },
        };
    }


    return options;
}