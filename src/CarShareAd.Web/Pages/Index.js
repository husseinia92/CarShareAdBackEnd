var l = abp.localization.getResource('CarShareAd');
const vehicleIcon = L.icon({
    iconUrl: '/images/car.png',
    iconSize: [16, 16],
    iconAnchor: [16, 32],
    popupAnchor: [0, -32]
});
let map;
let markers = [];
initializeMap(31.980935, 35.869328, 12);
let connection;
let isConnectionStarted = false;
var isFirstLoad = true;
let isLive = true;
/*let isExpiredMsg = false;*/
var isRTL = document.documentElement.dir === 'rtl';
var ctx = document.getElementById('daily-statistics-chart').getContext('2d');
var dailyStatisticsChart = new Chart(ctx, {
    type: 'bar',
    data: {
        labels: [],
        datasets: [{
            label: '',
            data: [],
            backgroundColor: 'rgba(75, 192, 192, 0.2)',
            borderColor: 'rgba(75, 192, 192, 1)',
            borderWidth: 1
        }]
    },
    options: {
        scales: {
            y: {
                beginAtZero: true,
                ticks: {
                    stepSize: 0.1,
                    min: 0,
                    max: 1,
                },
                position: isRTL ? 'right' : 'left'
            }
        },
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
            legend: {
                display: false
            },
            tooltip: {
                enabled: true
            }
        }
    }
});

document.addEventListener('DOMContentLoaded', () => {
    const divHubInfo = document.getElementById('divHubInfo');
    function toggleLive() {
        isLive = !isLive;
        if (isLive) {
            var adId = $('#AdvertisementId').val();
            var startDate = $('#StartDate').val();
            var language = isRTL ? 'AR' : 'EN';
            setupSignalRConnection(adId, startDate, language);

            divHubInfo.classList.add('active');
            divHubInfo.setAttribute('data-tooltip', l('DisableHubUpdate'));

            divHubInfo.style.backgroundColor = 'red';
            divHubInfo.querySelector('.text').textContent = l('LIVE');
        } else {
            if (isConnectionStarted) {
                stopSignalRConnection();
            }

            divHubInfo.classList.remove('active');
            divHubInfo.setAttribute('data-tooltip', l('EnableHubUpdate'));

            divHubInfo.style.backgroundColor = 'gray';
            divHubInfo.querySelector('.text').textContent = l('NotLive');
        }
    }

    divHubInfo.addEventListener('click', toggleLive);

    divHubInfo.setAttribute('data-tooltip', l('DisableHubUpdate'));
});


$(document).ready(function () {
    var adId = "00000000-0000-0000-0000-000000000000"
    var hasQueryString = window.location.search !== '';
    if (hasQueryString) {
        var urlParams = new URLSearchParams(window.location.search);
        adId = urlParams.get('id');
    }
    else {
        adId = $('#AdvertisementId').val();
        $('#btn-Back').hide();
    }

    var startDate = $('#HiddenStartDate').val();
    var endDate = $('#HiddenEndDate').val();
    $('#StartDate').val(formatDate(startDate));
    $('#EndDate').val(formatDate(endDate));
    var language = isRTL ? 'AR' : 'EN';

    fetchAndUpdateTiles();
    fetchAndUpdateMap();
    fetchAndUpdateChart();
    if (isLive) {
        setupSignalRConnection(adId, startDate, language);
    }
    isFirstLoad = false;
});

function padNumber(num) {
    return ('0' + num).slice(-2);
}

function formatDate(dateString) {
    if (isRTL) {
        var date = new Date(dateString);
        var month = padNumber(date.getMonth() + 1);
        var day = padNumber(date.getDate());
        var year = date.getFullYear();
        //var hours = padNumber(date.getHours());
        //var minutes = padNumber(date.getMinutes());
        //var seconds = padNumber(date.getSeconds());
        /*return `${month}/${day}/${year} ${hours}:${minutes}`;*/
        return `${month}/${day}/${year}`;
    }
    else {
        var date = new Date(dateString);
        var month = padNumber(date.getMonth() + 1);
        var day = padNumber(date.getDate());
        var year = date.getFullYear();
        //var hours = date.getHours();
        //var minutes = ('0' + date.getMinutes()).slice(-2);
        //var seconds = ('0' + date.getSeconds()).slice(-2);
        //var ampm = hours >= 12 ? 'PM' : 'AM';
        //hours = hours % 12;
        //hours = hours ? hours : 12;
        //return `${month}/${day}/${year} ${hours}:${minutes}:${seconds} ${ampm}`;
        return `${month}/${day}/${year}`;
    }
}

$('#AdvertisementId, #StartDate, #EndDate').change(function () {
    if (!isFirstLoad) {
        var adId = $('#AdvertisementId').val();
        if (adId && $(this).attr('id') === 'AdvertisementId') {
            $.ajax({
                url: `/Index?handler=ChangeAdvertisement&advertisementId=${adId}`,
                type: 'GET',
                data: {
                    advertisementId: adId,
                },
                success: function (response) {
                    if (response.hiddenStartDate) {
                        var formattedStartDate = formatDate(response.hiddenStartDate);
                        $('#StartDate').val(formattedStartDate);
                    }
                    if (response.hiddenEndDate) {
                        var formattedEndDate = formatDate(response.hiddenEndDate);
                        $('#EndDate').val(formattedEndDate);
                    }

                    if (isConnectionStarted) {
                        stopSignalRConnection();
                    }

                    fetchAndUpdateTiles();
                    fetchAndUpdateMap();
                    fetchAndUpdateChart();

                    if (isLive) {
                        var adId = $('#AdvertisementId').val();
                        var startDate = $('#StartDate').val();
                        var language = isRTL ? 'AR' : 'EN';
                        setupSignalRConnection(adId, startDate, language);
                    }
                }
            });
        }
        else {
            if (isConnectionStarted) {
                stopSignalRConnection();
            }

            fetchAndUpdateTiles();
            fetchAndUpdateMap();
            fetchAndUpdateChart();

            if (isLive) {
                var adId = $('#AdvertisementId').val();
                var startDate = $('#StartDate').val();
                var language = isRTL ? 'AR' : 'EN';
                setupSignalRConnection(adId, startDate, language);
            }
        }

        //if (isExpiredMsg) {
        //    divHubInfo.classList.add('active');
        //    divHubInfo.setAttribute('data-tooltip', l('DisableHubUpdate'));
        //    divHubInfo.style.backgroundColor = 'red';
        //    divHubInfo.querySelector('.text').textContent = l('LIVE');
        //    divHubInfo.style.removeProperty('pointer-events'); 
        //    divHubInfo.style.removeProperty('cursor'); 
        //    isExpiredMsg = false;
        //}
    }
});

function setupSignalRConnection(adId, startDate, language) {
    connection = new signalR.HubConnectionBuilder()
        .withUrl(`/boardHub?advertisementId=${adId}&startDate=${startDate}&lang=${language}`)
        .withAutomaticReconnect()
        .configureLogging(signalR.LogLevel.Information)
        .build();

    connection.start().then(function () {
        isConnectionStarted = true;
    }).catch(function (err) {
        console.error('Error starting connection:', err.toString());
    });

    connection.on("ReceiveLocations", function (message) {
        if ($('#StartDate').val() === '') {
            var hiddenStartDate = $('#HiddenStartDate').val();
            $('#StartDate').val(formatDate(hiddenStartDate));
        }

        var hiddenEndDate = $('#HiddenEndDate').val();
        $('#EndDate').val(formatDate(hiddenEndDate));
        updateLocations(message);
    });

    connection.on("ReceiveTilesUpdate", function (message) {
        if (message) {
            if (message.isAdvertisementExpired) {
                location.reload();
                return;
            }
            //if (message.isAdvertisementExpired) {
            //    if (isConnectionStarted) {
            //        stopSignalRConnection();
            //    }
            //    divHubInfo.removeAttribute('data-tooltip');
            //    divHubInfo.style.backgroundColor = '#e65100	';
            //    divHubInfo.style.pointerEvents = 'none';
            //    divHubInfo.style.cursor = 'not-allowed';
            //    divHubInfo.querySelector('.text').textContent = abp.utils.formatString(l('DashboardWarningAdvertisementExpired'), message.advertisementName);
            //    isExpiredMsg = true;
            //    return;
            //}  
               
            $('#total-vehicles-showing-ad').text(message.totalNumberOfVehicles);
            $('#total-faces-displayed').text(message.totalAdDisplay);
            $('#total-ad-time').text(message.formattedTotalAdTime);

            if (message.isLeadFeatureDisabled && message.leadScanCountFiltered === 0 && message.leadCountFiltered === 0) {
                $('#leads-count').html('<i class="icon-lock icon-1x icon-white" data-bs-toggle="tooltip" data-bs-placement="top" title="Service disabled"></i>');
                $('.icon-lock').attr('title', l('FeatureDisabled'));
            }
            else {
                $('#leads-count').text(`${l('ScannedLeads')} ${message.leadScanCountFiltered} - ${l('AddedLeads')} ${message.leadCountFiltered}`);
            }

            if (message.isVoucherFeatureDisabled && message.voucherScanCountFiltered === 0 && message.voucherDownloadsCountFiltered === 0) {
                $('#total-vouchers').html('<i class="icon-lock icon-1x icon-white" data-bs-toggle="tooltip" data-bs-placement="top" title="Service disabled"></i>');
                $('.icon-lock').attr('title', l('FeatureDisabled'));
            }
            else {
                $('#total-vouchers').text(`${l('ScannedVouchers')} ${message.voucherScanCountFiltered} - ${l('DownloadedVouchers')} ${message.voucherDownloadsCountFiltered}`);
            }
            if (message.isExternalResourceURLFeatureDisabled && message.externalUrlScanCountFiltered === 0) {
                $('#total-advertisement-redirects').html('<i class="icon-lock icon-1x icon-white" data-bs-toggle="tooltip" data-bs-placement="top" title="Service disabled"></i>');
                $('.icon-lock').attr('title', l('FeatureDisabled'));
            }
            else {
                $('#total-advertisement-redirects').text(message.externalUrlScanCountFiltered);
            }
        }
    });

    connection.on("ReceiveChartUpdate", function (message) {
        if (message) {
            updateChart(message);
        }
    });
}

function fetchAndUpdateTiles() {
    var advertisementId = $('#AdvertisementId').val();
    var fromDate = $('#StartDate').val();
    var toDate = $('#EndDate').val();

    fetch(`/Index?handler=FilteredData&advertisementId=${advertisementId}&fromDate=${fromDate}&toDate=${toDate}`)
        .then(response => response.json())
        .then(data => {
            if (data.error) {
                console.error(data.error);
                return;
            }

            $('#total-vehicles-showing-ad').text(data.totalNumberOfVehicles);
            $('#total-faces-displayed').text(data.totalAdDisplay);
            $('#total-ad-time').text(data.formattedTotalAdTime);

            if (data.isLeadFeatureDisabled && data.leadScanCountFiltered === 0 && data.leadCountFiltered === 0) {
                $('#leads-count').html('<i class="icon-lock icon-1x icon-white" data-bs-toggle="tooltip" data-bs-placement="top" title="Service disabled"></i>');
                $('.icon-lock').attr('title', l('FeatureDisabled'));
            }
            else {
                $('#leads-count').text(`${l('ScannedLeads')} ${data.leadScanCountFiltered} - ${l('AddedLeads')} ${data.leadCountFiltered}`);
            }

            if (data.isVoucherFeatureDisabled && data.voucherScanCountFiltered === 0 && data.voucherDownloadsCountFiltered === 0) {
                $('#total-vouchers').html('<i class="icon-lock icon-1x icon-white" data-bs-toggle="tooltip" data-bs-placement="top" title="Service disabled"></i>');
                $('.icon-lock').attr('title', l('FeatureDisabled'));
            }
            else {
                $('#total-vouchers').text(`${l('ScannedVouchers')} ${data.voucherScanCountFiltered} - ${l('DownloadedVouchers')} ${data.voucherDownloadsCountFiltered}`);
            }

            if (data.isExternalResourceURLFeatureDisabled && data.externalUrlScanCountFiltered === 0) {
                $('#total-advertisement-redirects').html('<i class="icon-lock icon-1x icon-white" data-bs-toggle="tooltip" data-bs-placement="top" title="Service disabled"></i>');
                $('.icon-lock').attr('title', l('FeatureDisabled'));
            }
            else {
                $('#total-advertisement-redirects').text(data.externalUrlScanCountFiltered);
            }
        })
        .catch(error => console.error('Error fetching filtered data:', error));
}

function fetchAndUpdateChart(advertisementId, fromDate, toDate) {
    var advertisementId = $('#AdvertisementId').val();
    var fromDate = $('#StartDate').val();
    var toDate = $('#EndDate').val();

    $.ajax({
        url: '/Index?handler=DailyStatistics',
        data: {
            advertisementId: advertisementId,
            startDate: fromDate,
            endDate: toDate
        },
        success: function (data) {
            if (data) {
                updateChart(data);
            }
        }
    });
}

function fetchAndUpdateMap() {
    var advertisementId = $('#AdvertisementId').val();
    var fromDate = $('#StartDate').val();
    var toDate = $('#EndDate').val();
    $.ajax({
        url: '/Index?handler=VehiclesGeoLocations',
        type: 'GET',
        data: {
            advertisementId: advertisementId,
            startDate: fromDate,
            endDate: toDate
        },
        success: function (data) {
            updateLocations(data);
        },
    });
}

function updateChart(data) {
    if (data != null) {
        var labels = data.map(item => item.dayOfWeek);
        var values = data.map(item => item.totalFacesDisplayed);
        dailyStatisticsChart.data.labels = labels;
        dailyStatisticsChart.data.datasets[0].data = values;
        dailyStatisticsChart.update();
    }
}

function initializeMap(lat, lng, zoomLevel) {
    if (map) {
        map.remove();
    }

    map = L.map('map').setView([lat, lng], zoomLevel);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19
    }).addTo(map);

    hideMapFlag();
}

function hideMapFlag() {
    var attributionControl = document.querySelector('.leaflet-control-attribution.leaflet-control');
    if (attributionControl) {
        attributionControl.style.display = 'none';
    }
}

document.addEventListener('DOMContentLoaded', function () {
    hideMapFlag();
});

function stopSignalRConnection() {
    return connection.stop()
        .then(function () {
            isConnectionStarted = false;
            console.log('SignalR connection stopped.');
        })
        .catch(function (err) {
            console.error('Error stopping connection:', err.toString());
        });
};

document.addEventListener('DOMContentLoaded', function () {
    const backButton = document.getElementById('btn-Back');
    backButton.addEventListener('click', function (event) {
        event.preventDefault();
        window.location.href = '/MyAdvertisements';
    });
});

document.addEventListener('DOMContentLoaded', function () {
    const iconElement = document.getElementById('icon-Arrow');
    if (isRTL) {
        document.body.classList.add('rtl');
        document.body.classList.remove('ltr');
        iconElement.classList.add('fa-arrow-right');
    } else {
        document.body.classList.add('ltr');
        document.body.classList.remove('rtl');
        iconElement.classList.add('fa-arrow-left');
    }
});

document.getElementById('fullscreenButton').addEventListener('click', function () {
    const mapContainer = document.getElementById('map');

    if (!document.fullscreenElement) {
        mapContainer.requestFullscreen();
    }
});

const fullscreenButton = document.getElementById('fullscreenButton');
fullscreenButton.addEventListener('mouseover', function () {
    fullscreenButton.setAttribute('data-tooltip', l('MapMaximize'));
});

//document.getElementById('fullscreenButtonChart').addEventListener('click', function () {
//    const chartContainer = document.getElementById('daily-statistics-chart');

//    if (!document.fullscreenElement) {
//        chartContainer.requestFullscreen();
//    }
//});

//const fullscreenButtonChart = document.getElementById('fullscreenButtonChart');
//fullscreenButtonChart.addEventListener('mouseover', function () {
//    fullscreenButtonChart.setAttribute('data-tooltip', l('MapMaximize'));
//});

function updateLocations(message) {
    markers.forEach(function (marker) {
        map.removeLayer(marker);
    });
    markers = [];

    if (message && message.length > 0) {
        message.forEach(function (location) {
            if (location.lat && location.lng) {
                const marker = L.marker([location.lat, location.lng], { icon: vehicleIcon }).addTo(map);
                markers.push(marker);
            }
        });
    }
}


$('#AdvertisementId').select2({
    language: {
        noResults: function () {
            return l('Select2NoResultsFoundMessage');
        }
    },
    escapeMarkup: function (markup) {
        return markup;
    }
});

if (!isRTL) {
    $('#AdvertisementId').on('select2:open', function () {
        $(this).next('.select2-container').find('.select2-selection--single').css('background-color', '#F5F5F7');
    });
}

$('#AdvertisementId').on('select2:close', function () {
    $(this).next('.select2-container').find('.select2-selection--single').css('background-color', '#FFFFFF');
});

$('#AdvertisementId').on('select2:select', function () {
    $(this).next('.select2-container').find('.select2-selection--single').css('background-color', '#FFFFFF');
});

$('#AdvertisementId').on('select2:open', function () {
    let searchField = document.querySelector('.select2-container--open .select2-search__field');
    if (searchField) {
        searchField.focus();
    }
});