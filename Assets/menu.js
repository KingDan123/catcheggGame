#pragma strict
private var bw=120;
private var bh=40;
private var menu1=Rect(100,40,bw,bh);
private var menu2=Rect(100,100,bw,bh);
function Start () {
	
}

function Update () {
	
}
function OnGUI()
{
if(GUI.Button(menu1,"START GAME"))
{
Application.LoadLevel(1);
}
if(GUI.Button(menu2,"EXIT"))
{
Application.Quit();
Debug.Log("Game exit");
}

}