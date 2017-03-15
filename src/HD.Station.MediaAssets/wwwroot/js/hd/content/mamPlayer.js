
var duration = 0;
var timeCurrent =0;
var tval;
var rate =1;

var newTime =0;
var counter =0;
jQuery(document).ready(function(){
    //    rend();
    
    
    })
function rend(){
    
    $('#player0').html('<video width="640" height="400" id="player1" poster="hdvietnam.png"' +
        'src="' +
        $('#streamUrl').attr("name") +
        '" >' +
        '</video>' +
        '<div class="mejs-controls"  style="display: block; visibility: visible;">' +
        '<div  id="ppIcon" class="mejs-button mejs-playpause-button mejs-play">' +
        '<button title="Play/Pause" id="pp" type="button"></button>'+
        '</div>'+
        
        ' <div class="mejs-time mejs-currenttime-container">'+
        '<span id="curentTime" class="mejs-currenttime">00:00:00.00</span> <br/><br/>'+
        '<div id="status"></div>'+
        '</div>  <div class="mejs-time-rail" style="width: 72%;">   <span id="timeTotal"  class="mejs-time-total" style="width: 70%;">    <span id="timeLoaded" class="mejs-time-loaded" style="width: 0px;"></span>'+
        '  <span id="timeCurrent" class="mejs-time-current" style="width: 0px;"></span>   </span>       </div>        <div class="mejs-time mejs-duration-container">           <span id="duration" class="mejs-duration">00:00:00.00</span>'+        
        '</div>'+
        '</div>'
        )
    init();
    
    $("#timeTotal").click(function(e){
        handleMouseOverClick(e);
    }); 
    $("#timeTotal").mousemove(function(e){
        handleMouseOver(e);
    });
    $("#timeTotal").mouseout(function(e){
        $("#status").text(''); 
    });

}
function init(){
    elementPlayer =   MediaElement('player1', {
        success: function(me) {
            me.pause();
            if(me.paused){
                document.getElementById('ppIcon').className="mejs-button mejs-playpause-button mejs-play";
            }else
                document.getElementById('ppIcon').className="mejs-button mejs-playpause-button mejs-pause";
            document.getElementById('pp')['onclick'] = function() {
                if (me.paused){
                    me.play();
                }
                else{
                    me.pause();
                }
                if(me.paused){
                    document.getElementById('ppIcon').className="mejs-button mejs-playpause-button mejs-play";
                }else
                    document.getElementById('ppIcon').className="mejs-button mejs-playpause-button mejs-pause";
            };
        
        
        }
    });


}
function handleMouseOver(e){
    var x = e.pageX;
    var offset = $("#timeTotal").offset();
    var width = $("#timeTotal").width();
    var percentage = 0;
    duration = elementPlayer.duration;
    //    alert("x: "+ x + "left: " +offset.left + "width + offset: " + (width+offset.left))
    if (x > offset.left && x <= width + offset.left) {
        percentage = ((x - offset.left) / width);
        if(duration)
            newTime =  percentage * duration;
        else
            newTime = elementPlayer.currentTime;
    //            alert("per: " + percentage +" --- duration: " + duration + " ---- newtime: "+ newTime);
    // seek to where the mouse is
    // position floating time box
    }
    document.getElementById('status').innerHTML = ("go to: " +convertTimeToString(newTime)); 
}
function handleMouseOverClick(e){
    elementPlayer.setCurrentTime(newTime);
    
//    alert(subIndex);
//    $("#curentTime").text(convertTimeToString(elementPlayer.currentTime));

}
function buildCurrentProgress(time_Current,_duration ){
    var total_width =  $("#timeTotal").width();
    var style_width = parseInt((time_Current/_duration)*total_width);
    $("#timeCurrent").width(style_width);
}

function timeStep() {
    timeCurrent = elementPlayer.currentTime;
    if(timeCurrent >= duration){
        hdstop();
    }
    $("#curentTime").text(convertTimeToString(timeCurrent));
    //    document.getElementById('curentTime').innerHTML = convertTimeToString(timeCurrent);
    buildCurrentProgress(timeCurrent, duration);
}

function abc(){
    counter ++;
    hdplay();
    duration = elementPlayer.duration;
    if(duration==0 && counter < 4) setTimeout("abc();",500);
    else if(duration>0)
        $("#duration").text(convertTimeToString(duration));
    else hdstop();
}
var pers =0;
var seconds =0;

function onShowPlayer(){
    //    document.getElementById('data').className = 'hidden';
    //    document.getElementById('subtitlef').className = '';
    counter =0;
    hdplay();
    if(!elementPlayer.paused){
        document.getElementById('ppIcon').className="mejs-button mejs-playpause-button mejs-pause";        
    }
    //    tval = setInterval(timeStep, 40); 
    setTimeout(abc, 500); 
}
function onHidePlayer(){
    hdstop();
    
    clearInterval(tval);
}
function changePPIcon(){
    if(elementPlayer.paused){
        document.getElementById('ppIcon').className="mejs-button mejs-playpause-button mejs-play";
    }else{
        document.getElementById('ppIcon').className="mejs-button mejs-playpause-button mejs-pause";
    }
}
function hdstop(){
    try{
        elementPlayer.pause();
    }catch(ex){
        try{
            elementPlayer.stop();
        }
        catch(e){
            
        }
    }
    clearInterval(tval);

    changePPIcon();
}

function hdplay(){
    elementPlayer.play();
    ffb = false;
    tval = setInterval(timeStep, 40); 
    changePPIcon();
}




function pnp(){
    if(elementPlayer.paused) hdplay();
    else hdstop();
}

var btClick = false;
var onFrame = false;
var fwd = false;
function fwdClick(){
    fwd = true;
    btClick = true;
    elementPlayer.pause();
    frameByFrame();
}
function prevClick(){
    fwd = false;
    btClick = true;
    frameByFrame();
}
function frameByFrame(){
    if(elementPlayer.paused){
        onFrame = true;
    }
    if(fwd){
        newTime = elementPlayer.currentTime + 0.040;
    }else{
        newTime = elementPlayer.currentTime - 0.040;
    }
    elementPlayer.setCurrentTime(newTime);
    setTimeout(faster,300);
}
var valRate;
function faster(){
    if(btClick){
        
        if(fwd){
            //            valRate = setInterval(fastFwd, 200);
            elementPlayer.playbackRate= 8;
            hdplay();
        }else{
            hdstop();
            valRate = setInterval(fastPrev, 5);
        }
    }
}
function fastFwd(){
    if(btClick){
        if(onFrame){
            hdplay();
        }
        if(fwd){
            rate +=4;
            if(rate >= 16) {
                rate =16;
                clearInterval(valRate);
            }
            elementPlayer.playbackRate= rate;
        }
    }else
        elementPlayer.playbackRate=1;
}
function changeX(speed){
    if(elementPlayer.paused){
        elementPlayer.playbackRate = speed;
        hdplay();
    }else {
        elementPlayer.playbackRate = speed;
    }
        
}
function fastPrev(){
    if(btClick){
        newTime = elementPlayer.currentTime - 0.04;
        elementPlayer.setCurrentTime(newTime) ;
    }
}
function normalPlay(){
    //    btClick = false;
    //    if(onFrame){
    //        hdstop();
    //        onFrame = false;
    //    }else if(!fwd){
    //        
    //        hdplay();
    //    }
    hdplay();
    clearInterval(valRate);
    elementPlayer.playbackRate = 1;
}