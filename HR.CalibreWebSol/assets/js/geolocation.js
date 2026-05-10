this.myLatitude = 0;
this.myLongitude = 0;

function geoFindMe() {
    var outputLocation = document.getElementById("gUILocation");
    var outputLatitude = document.getElementById("gUILatitude");
    var outputLongitude = document.getElementById("gUILongitude");
    
    if (!navigator.geolocation) {
        alert("Geolocation is not supported by your browser,please upgrade your browser.");
        $('#InOutTimeDivId2').hide();
        return;
    }

    function success(position) {
        var latitude = position.coords.latitude;
        var longitude = position.coords.longitude;

        outputLatitude.value = latitude;
        outputLongitude.value = longitude;       

        var mapOptions = {
            center: new google.maps.LatLng(latitude, longitude),
            mapTypeId: google.maps.MapTypeId.ROADMAP,
            zoom: 13
        };
        var map = new google.maps.Map(document.getElementById("map-canvas"),
            mapOptions);

        var myLatlng = new google.maps.LatLng(latitude, longitude);


        var myPosition = new google.maps.Marker({
            position: myLatlng,
            map: map,
            animation: google.maps.Animation.DROP,
            title: "YOU ARE HERE!!!"
        });
        var geocoder;
        var marker;
        var infowindow = new google.maps.InfoWindow({ maxWidth: 350 });
        var accuracyStatus;
        if (position.coords.accuracy < 100) {
            accuracyStatus = "<strong style=\"color:green;\"><span class=\"glyphicon glyphicon-ok\"></span>Accuracy : " + position.coords.accuracy + " (Good)</strong>";
        }
        else {
            accuracyStatus = "<strong style=\"color:red;\"><span class=\"glyphicon glyphicon-warning-sign\"></span>Accuracy : " + position.coords.accuracy + " (Poor)</strong>";
        }
        geocoder = new google.maps.Geocoder();
        geocoder.geocode({ 'latLng': myLatlng }, function (results, status) {
            if (status == google.maps.GeocoderStatus.OK) {
                if (results[3]) {
                    map.setZoom(15);
                    marker = new google.maps.Marker({
                        position: myLatlng,
                        map: map
                    });
                    outputLocation.value = results[1].formatted_address;
                    $('#InOutTimeDivId').show();
                    $('#InOutTimeDivIdLoc').show();
                    
                    $('#InOutTimeDivId2').hide();
                }
            }
            else {
                alert("Couldn't determine your location name due to: " + status);
                $('#InOutTimeDivId').html("");
                $('#InOutTimeDivId').hide();
                $('#InOutTimeDivIdLoc').hide();
                $('#InOutTimeDivId1').show();
                $('#InOutTimeDivId2').hide();
            }
        });
        if (position.coords.accuracy > 1000) {
        }
        else {
            navigator.geolocation.clearWatch(watchid);
            return;
        }
    };
    function error(error) {
        $('#InOutTimeDivId').html("");
        $('#InOutTimeDivId').hide();
        $('#InOutTimeDivIdLoc').hide();
        $('#InOutTimeDivId1').show();
        $('#InOutTimeDivId2').hide();
    }
    var geo_options = {
        enableHighAccuracy: true,
        maximumAge: 30000,
        timeout: 27000
    };
    var watchid = navigator.geolocation.watchPosition(success, error, geo_options);
}