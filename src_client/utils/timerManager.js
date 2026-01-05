import CustomEvent from "../utils/customEvents/eventsHandler";

class TimerManagerClass {
    constructor() {
        this.list = {};
    }

    create(name, time, timeFunction, returnFunction) {
        if (this.list.hasOwnProperty(name))
            this.stop(name);

            var intervalFunc = () => {
                if (typeof(timeFunction) == 'function')
                    timeFunction(this.list[name].Time);

                    this.list[name].Time -= 1;

                if (this.list[name].Time <= 0) {
                    this.stop(name);
                }
            }

            this.list[name] = {
            Interval: setInterval(() => intervalFunc(), 1000),
            Time: time,
            Return: returnFunction,
        }
    }

    stop(name) {
        if (!this.list.hasOwnProperty(name)) return;

        if (typeof(this.list[name].Return) == 'function')
            this.list[name].Return();

        clearInterval(this.list[name].Interval)
        delete this.list[name];
    }
}

var TimerManager = new TimerManagerClass();
export default TimerManager;