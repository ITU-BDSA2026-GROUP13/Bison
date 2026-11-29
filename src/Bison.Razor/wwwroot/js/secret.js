function disable_all_buttons() {
    const allButtons = document.querySelectorAll(
        'button, input[type="button"], input[type="submit"], input[type="reset"]'
    );

    allButtons.forEach((button) => {
        button.disabled = true;
    });
}

function enable_all_buttons() {
    const allButtons = document.querySelectorAll(
        'button, input[type="button"], input[type="submit"], input[type="reset"]'
    );

    allButtons.forEach((button) => {
        button.disabled = false;
    });
}


const secretButton = document.querySelector("#secret button");
if (secretButton) {
    secretButton.addEventListener("click", () => {
        disable_all_buttons();
        do_67();
    });
}

function show67Text() {
    const text = document.createElement("div");
    text.textContent = "6 7";

    text.style.position = "fixed";
    text.style.inset = "0"; //Sørger for at div fylder hele skærmen.

    //center that "sand area tæt ved the vand"
    text.style.display = "flex";
    text.style.alignItems = "center";
    text.style.justifyContent = "center";
    text.style.textAlign = "center";

    text.style.fontSize = "40vmin";           
    text.style.fontWeight = "bold";
    text.style.fontFamily = "Impact, 'Arial Black', sans-serif";
    text.style.color = "black";         
    text.style.visibility = "visible"; 

    document.body.appendChild(text);

    //Pop effekt sådan ind og ud ind og (ja måske lidt goofy men ville have mega speed lol)
    text.animate([
        { transform: "scale(0)", opacity: 0 },
        { transform: "scale(1.2)", opacity: 1},
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" },
        { transform: "scale(1)" },
        { transform: "scale(1.2)" }
    ], { duration: 2400});

    return text;
}

function do_67() {
    const html = document.body.innerHTML;               //gemmer html for vores originale page

    //Lav kopi af venstre side af page
    const leftCopy = document.createElement("div");

    leftCopy.innerHTML = html;
    leftCopy.style.position = "fixed";                  //Låser position basically
    leftCopy.style.inset = "0";                         //Hurtig måde at lave top, right, bottom, left = 0.
    leftCopy.style.clipPath = "inset(0 50% 0 0)";       //50% right så trimmer 50% fra højre side (da position er fixed og vi derfor ikke flytter os)
    leftCopy.style.background = getComputedStyle(document.body).backgroundColor;
    leftCopy.style.visibility = "visible";


    //Lav kopi af højre side
    const rightCopy = document.createElement("div");

    rightCopy.innerHTML = html;
    rightCopy.style.position = "fixed";
    rightCopy.style.inset = "0";
    rightCopy.style.clipPath = "inset(0 0 0 50%)";   //Her så 50% left så trimmes 50% fra venstre side.
    rightCopy.style.background = getComputedStyle(document.body).backgroundColor;
    rightCopy.style.visibility = "visible";


    //Tilføj til siden
    document.body.appendChild(leftCopy);
    document.body.appendChild(rightCopy);
    document.body.style.visibility = "hidden";


    //Start animation...
    const six_seven_text = show67Text();
    const options = { duration: 300, iterations: 5 };

    const leftAnim = leftCopy.animate([
        { transform: "translateY(0)" },
        { transform: "translateY(-40px)" },
        { transform: "translateY(0)" },
        { transform: "translateY(40px)" },
        { transform: "translateY(0)" }
    ], options);

    const rightAnim = rightCopy.animate([
        { transform: "translateY(0)" },
        { transform: "translateY(40px)" },
        { transform: "translateY(0)" },
        { transform: "translateY(-40px)" },
        { transform: "translateY(0)" }
    ], options);

    //Ryd op efter animation, fjern kopierne og sæt visibility tilbage på normal page
    Promise.all([leftAnim.finished, rightAnim.finished]).then(() => {
        leftCopy.remove();
        rightCopy.remove();
        six_seven_text.remove();  
        document.body.style.visibility = "";
        enable_all_buttons();
    });
}