//convert string to date
const parseDate = (str) => {
    var mdy = str.split('/');
    return new Date(mdy[2], mdy[1] - 1, mdy[0]);
}
// pass date object and days
const addDays = (date, days) => {
    const copy = new Date(Number(date))
    copy.setDate(date.getDate() + days)
    return copy
}
//check date is vaild or not
const isValidDate=(str)=> {
    if (str == "") {
        return false;
    }
    else {
        let mdy = str.split('/');
        if (mdy.length == 3) {
            if (!isNaN(mdy[0]) && mdy[0] > 0 && mdy[0] <= 31) {
                if (!isNaN(mdy[1]) && mdy[1] > 0 && mdy[1] <= 12) {
                    if (!isNaN(mdy[2]) && parseInt(mdy[2]) > 1920 && mdy[2].length == 4) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
                else {
                    return false;
                }
            }
            else {
                return false;
            }
        }
        else {
            return false;
        }

    }
}
//return the today date object
const getToday = () => {
    var today = new Date();

    var dd = today.getDate();
    var mm = today.getMonth();

    var yyyy = today.getFullYear();
    if (dd < 10) {
        dd = '0' + dd;
    }
    if (mm < 10) {
        mm = '0' + mm;
    }
    return new Date(yyyy, mm, dd);
}
//return today as a date string
const getTodayString = () => {
    var today = new Date();

    var dd = today.getDate();
    var mm = today.getMonth()+1;

    var yyyy = today.getFullYear();
    if (dd < 10) {
        dd = '0' + dd;
    }
    if (mm < 10) {
        mm = '0' + mm;
    }
    return dd + '/' + mm + '/' + yyyy;
}
//pass the date object return date string
const getDateStringBydate = (today) => {
    var dd = today.getDate();
    var mm = today.getMonth() + 1;

    var yyyy = today.getFullYear();
    if (dd < 10) {
        dd = '0' + dd;
    }
    if (mm < 10) {
        mm = '0' + mm;
    }
    return dd + '/' + mm + '/' + yyyy;
}
//calculate dif of tow date object
const datediff=(first, second)=>{
    var Difference_In_Time = second.getTime() - first.getTime();
    var Difference_In_Days = Difference_In_Time / (1000 * 3600 * 24);
    return Difference_In_Days;
}