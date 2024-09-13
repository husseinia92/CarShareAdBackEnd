var l = abp.localization.getResource('CarShareAd');
const vehicleIcon = L.icon({
    iconUrl: '/images/car.png',
    iconSize: [32, 32],
    iconAnchor: [16, 32],
    popupAnchor: [0, -32]
});
let map;
initializeMap(31.972037, 35.855252, 6);
let connection;
let isConnectionStarted = false;
var isFirstLoad = true;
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

    fetchAndUpdateMap();
    fetchAndUpdateChart();
    fetchAndUpdateTiles();
    if (!$('#DisableHubUpdate').is(':checked')) {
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
        var hours = padNumber(date.getHours());
        var minutes = padNumber(date.getMinutes());
        var seconds = padNumber(date.getSeconds());
        return `${month}/${day}/${year} ${hours}:${minutes}`;
    }
    else {
        var date = new Date(dateString);
        var month = padNumber(date.getMonth() + 1);
        var day = padNumber(date.getDate());
        var year = date.getFullYear();
        var hours = date.getHours();
        var minutes = ('0' + date.getMinutes()).slice(-2);
        var seconds = ('0' + date.getSeconds()).slice(-2);
        var ampm = hours >= 12 ? 'PM' : 'AM';
        hours = hours % 12;
        hours = hours ? hours : 12;
        return `${month}/${day}/${year} ${hours}:${minutes}:${seconds} ${ampm}`;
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

                    var currentDate = new Date();
                    var hours = currentDate.getHours();
                    var minutes = ('0' + currentDate.getMinutes()).slice(-2);
                    hours = hours % 12;
                    hours = hours ? hours : 12;

                    var formattedCurrentDate = currentDate.getFullYear() + '/' +
                        ('0' + (currentDate.getMonth() + 1)).slice(-2) + '/' +
                        ('0' + currentDate.getDate()).slice(-2) + ' ' +
                        ('0' + hours).slice(-2) + ':' + minutes;
                    var seconds = ('0' + currentDate.getSeconds()).slice(-2);
                    var formattedDateForHubInfo = formattedCurrentDate + ':' + seconds;
                    var hubUpdatesIn = $('#HubUpdatesIn').val();
                    $('#txtHubInfo').text(l("HubUpdateInfoMessage", hubUpdatesIn, formattedDateForHubInfo));

                    if (isConnectionStarted) {
                        stopSignalRConnection();
                    }

                    fetchAndUpdateMap();
                    fetchAndUpdateChart();
                    fetchAndUpdateTiles();

                    if (!$('#DisableHubUpdate').is(':checked')) {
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

            fetchAndUpdateMap();
            fetchAndUpdateChart();
            fetchAndUpdateTiles();

            if (!$('#DisableHubUpdate').is(':checked')) {
                var adId = $('#AdvertisementId').val();
                var startDate = $('#StartDate').val();
                var language = isRTL ? 'AR' : 'EN';
                setupSignalRConnection(adId, startDate, language);
            }
        }
    }
});

$('#DisableHubUpdate').change(function () {
    if (this.checked) {
        $('#EnableHubUpdate').prop('checked', false);
        $('#divHubInfo').hide();
        if (isConnectionStarted) {
            stopSignalRConnection();
        }
        $('#DivDisableHubUpdate').hide();
        $('#DivEnableHubUpdate').show();
    }
});

$('#EnableHubUpdate').change(function () {
    if (this.checked) {
        $('#DisableHubUpdate').prop('checked', false);
        $('#divHubInfo').show();
        var adId = $('#AdvertisementId').val();
        var startDate = $('#StartDate').val();
        var language = isRTL ? 'AR' : 'EN';
        setupSignalRConnection(adId, startDate, language);
        $('#DivDisableHubUpdate').show();
        $('#DivEnableHubUpdate').hide();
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
        var currentDate = new Date();
        var hours = currentDate.getHours();
        var minutes = ('0' + currentDate.getMinutes()).slice(-2);
        hours = hours % 12;
        hours = hours ? hours : 12;
        var formattedCurrentDate = currentDate.getFullYear() + '/' +
            ('0' + (currentDate.getMonth() + 1)).slice(-2) + '/' +
            ('0' + currentDate.getDate()).slice(-2) + ' ' +
            ('0' + hours).slice(-2) + ':' + minutes;
        var seconds = ('0' + currentDate.getSeconds()).slice(-2);
        var formattedDateForHubInfo = formattedCurrentDate + ':' + seconds;
        var hubUpdatesIn = $('#HubUpdatesIn').val();
        $('#txtHubInfo').text(l("HubUpdateInfoMessage", hubUpdatesIn, formattedDateForHubInfo));
        $('#divHubInfo').show();
        $('#DivDisableHubUpdate').show();

        var hiddenEndDate = $('#HiddenEndDate').val();
        $('#EndDate').val(formatDate(hiddenEndDate));

        if (message && message.length > 0) {
            initializeMap(message[0].lat, message[0].lng, 6);
            message.forEach(function (location) {
                if (location.lat && location.lng) {
                    L.marker([location.lat, location.lng], { icon: vehicleIcon }).addTo(map);
                }
            });
        }
    });

    connection.on("ReceiveTilesUpdate", function (message) {
        if (message) {
            $('#total-vehicles-showing-ad').text(message.totalNumberOfVehicles);
            $('#total-faces-displayed').text(message.totalAdDisplay);
            $('#leads-count').text(message.leadScanCountFiltered);
            $('#total-ad-time').text(message.formattedTotalAdTime);
            $('#total-voucher-scans').text(message.voucherScanCountFiltered);
            $('#total-voucher-downloads').text(message.voucherDownloadsCountFiltered);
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
            $('#leads-count').text(data.leadScanCountFiltered);
            $('#total-ad-time').text(data.formattedTotalAdTime);
            $('#total-voucher-scans').text(data.voucherScanCountFiltered);
            $('#total-voucher-downloads').text(data.voucherDownloadsCountFiltered);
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
            if (data != null && data.length > 0) {
                initializeMap(data[0].lat, data[0].lng, 6);
                data.forEach(function (location) {
                    L.marker([location.lat, location.lng], { icon: vehicleIcon }).addTo(map);
                });
            } else {
                // Reinitialize map with default view if no locations are returned
                initializeMap(31.972037, 35.855252, 6);
            }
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

