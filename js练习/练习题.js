function separateLettersAndNumbers(str) {
    let newstr = "";
    for (let i = 0; i < str.length - 1; i++) {
        if((str[i] >= '0' && str[i] <= '9') && (str[i+1] < '0' || str[i+1] > '9')){
            newstr = newstr + str[i] + '-';
        }else if((str[i] < '0' || str[i] > '9') && (str[i+1] >= '0' && str[i+1] <= '9')){
            newstr = newstr + str[i] + '-';
        }
        else{
            newstr += str[i];
        }
    }
    newstr += str[str.length - 1]
  return newstr;
}
function separateLettersAndNumbersRegex(str) {
    return str.replace(/(\d)(?=\D)|(\D)(?=\d)/g, '$1$2-');
}

console.log(separateLettersAndNumbers("H3LL0W0RLD"))
console.log(separateLettersAndNumbersRegex("H3LL0W0RLD"))