var util = {
    renderAlert: function (msg) {
        this.renderConfirm({
            'title': msg,
            'left': 'Ok',
            'class': 'button',
            modal: true
        })

    },
    renderConfirm: function (config) {
        var wrapperClassName = 'notify_confirm_wrapper'
        var wrapperConfirm = document.getElementsByClassName(wrapperClassName)
        if (wrapperConfirm.length > 1) {
            console.error('className conflict')
        }
        wrapperConfirm = wrapperConfirm[0]
        if (wrapperConfirm) {
            document.body.removeChild(wrapperConfirm)
            wrapperConfirm = null
        }
        wrapperConfirm = this.getDom('div', wrapperClassName)
        if (config.class) {
            wrapperConfirm.className += ' ' + config.class
        }
        confirmDom = this.getDom('div', 'notify_confirm', [
            'text-align: center',
            'border: solid 1px #e0e0e0',
            'border-radius: 5px',
            'background-color: #fff',
            'position: fixed',
            'right: 0',
            'left: 0',
            'top: 50%',
            'margin: auto',
            'color: #666',
            'visibility: hidden',
            'width: 351px',
            'z-index: 9991'
        ])
        // render modal
        if (config.modal) {
            var modal = this.getDom('div', 'notify_confirm_modal', [
                'position: fixed',
                'top: 0',
                'bottom: 0',
                'right: 0',
                'left: 0',
                'background-color: #000',
                'opacity: 0.7',
                'z-index: 999'
            ])
            wrapperConfirm.appendChild(modal)
        }
        wrapperConfirm.appendChild(confirmDom)
        // render title
        var titleDom = this.getDom('div', 'notify_confirm_title', [
            'text-align: center',
            'color: #666',
            'padding: 23px 12px',
            'border-bottom: solid 1px #e0e0e0',
            //'max-height: 200px',
           // 'word-break: break-all'
        ])
        titleDom.innerText = config.title
        confirmDom.appendChild(titleDom)

        // render button
        var lb, rb

        if (config.right) {
            lb = this.getDom('div', 'notify_confirm_rb', [
                'width: 75px',
                'cursor: pointer',
                "background: #b00808",
                "color: #fff",
                "border-radius: 6px",
                "box-shadow: 2px 2px 7px #bdbdbd",
                "padding: 7px",
                "margin: 15px 10px 10px 0",
                "display: inline-block"
            ])
            lb.innerText = config.left
            lb.dataset.index = '0'
            confirmDom.appendChild(lb)
            rb = this.getDom('div', 'notify_confirm_lb', [
                'width: 75px',
                'cursor: pointer',
                "background: #0ea20e",
                "color: #fff",
                "border-radius: 6px",
                "box-shadow: 2px 2px 7px #bdbdbd",
                "padding: 7px",
                "margin: 15px 0 10px 0",
                "display: inline-block"

            ])
            rb.dataset.index = '1'
            rb.innerText = config.right
            confirmDom.appendChild(rb)
        } else {
            lb = this.getDom('div', 'notify_confirm_bb', [
                'width: 75px',
                'cursor: pointer',
                "background: #0ea20e",
                "color: #fff",
                "border-radius: 6px",
                "box-shadow: 2px 2px 7px #bdbdbd",
                "padding: 7px",
                "margin: 15px 0 10px 0",
                "display: inline-block"
            ])
            lb.innerText = config.left
            lb.dataset.index = 1
            confirmDom.appendChild(lb)
        }
        try {
            try {
                wrapperConfirm.getElementsByClassName("notify_confirm_bb")[0].addEventListener('click', function (e) {
                    if (config.fn) {
                        config.fn(e.target.dataset.index)
                    }
                    if (e.target.dataset.index || config.modal) {
                        document.body.removeChild(wrapperConfirm)
                    }
                })
            }
            catch (ex) { }
            wrapperConfirm.getElementsByClassName("notify_confirm_rb")[0].addEventListener('click', function (e) {
                if (config.fn) {
                    config.fn(e.target.dataset.index)
                }
                if (e.target.dataset.index || config.modal) {
                    document.body.removeChild(wrapperConfirm)
                }
            })
            wrapperConfirm.getElementsByClassName("notify_confirm_lb")[0].addEventListener('click', function (e) {
                if (config.fn) {
                    if (config.href != "") {
                        //alert()
                        window.location = config.href;
                    }
                    config.fn(e.target.dataset.index)
                }
                if (e.target.dataset.index || config.modal) {
                    document.body.removeChild(wrapperConfirm)
                }
            })
            document.onkeyup = function (e) {
                if (e.keyCode === 27) {
                    if (config.fn) {
                        config.fn(0)
                    }
                    if (e.target.dataset.index || config.modal) {
                        document.body.removeChild(wrapperConfirm)
                    }
                    rb.dataset.index = '0';
                }
            };
        }
        catch (ex) { }
        // animation
        document.body.appendChild(wrapperConfirm)
        this.attachAnimation(confirmDom)
    },
    attachAnimation: function (confirmDom) {
        // animation
        var scale = 5
        var duration = '300ms'
        var timeFunction = 'ease'
        confirmDom.style[this.detectTransition[0]] = this.detectTransform
        confirmDom.style[this.detectTransform] = 'scale(' + 1 / scale + ')'
        confirmDom.style[this.detectTransition[0] + 'TimingFunction'] = timeFunction
        confirmDom.style[this.detectTransition[0] + 'Duration'] = duration

        confirmDom.getBoundingClientRect()
        confirmDom.style.visibility = 'visible'
        confirmDom.style[this.detectTransform] = 'scale(1) translate(0, -50%)'
    },
    getDom: function (tagName, className, styles) {
        var dom = document.createElement(tagName)
        if (styles && styles.length > 0) {
            this.addCssRule('.' + className + '[notify]', styles)
        }
        dom.className = className
        dom.setAttribute('notify', '')
        return dom
    },
    detectTransition: (function () {
        var t
        var el = document.createElement('surface')
        var transitions = {
            'transition': 'transitionend',
            'OTransition': 'oTransitionEnd',
            'MozTransition': 'transitionend',
            'WebkitTransition': 'webkitTransitionEnd'
        }
        for (t in transitions) {
            if (el.style[t] !== undefined) {
                return [t, transitions[t]]
            }
        }
    })(),
    detectTransform: (function () {
        var t
        var el = document.createElement('surface')
        var transforms = [
            'transform',
            'OTransform',
            'MozTransform',
            'WebkitTransform'
        ]
        for (t in transforms) {
            if (el.style[transforms[t]] !== undefined) {
                return transforms[t]
            }
        }
    })(),
    addCssRule: (function () {
        function createStyleSheet() {
            var head = document.head || document.getElementsByTagName('head')[0];
            var style = document.createElement('style');
            style.type = 'text/css';
            if (!head.contains(sheet)) {
                var before = head.querySelector('style')
                head.insertBefore(style, before)
            }
            return style;
        }
        var sheet = createStyleSheet();
        return function (selector, rules, index) {
            index = index || 0;
            rules = selector + " {" + rules.join(';') + "}"
            if (document.all) {
                if (sheet.styleSheet.cssText.indexOf(rules) === -1) {
                    sheet.styleSheet.cssText += rules
                }
            } else {
                if (sheet.innerHTML.indexOf(rules) === -1) {
                    sheet.innerHTML += rules
                }
            }
            // if (sheet.insertRule) {
            //     sheet.insertRule(selector + "{" + rules + "}", index)
            // } else if (sheet.addRule) {
            //     sheet.addRule(selector, rules, index)
            // }
        }
    })(),
    timeoutId: ''
}
var Notify = {

    alert: function (msg) {
       // event.preventDefault();
        util.renderAlert(msg)
    },
    confirm: function (config) {
        try { event.preventDefault(); } catch (ex) {}
        if (Object.prototype.toString.call(config) !== '[object Object]') {
            throw new SyntaxError('argument config error')
        }
        var _config = {
            title: 'Confirm Dialog',
            left: 'Cancel',
            right: 'Ok',
            class: 'button',
            modal: true,
            href: config.href,
            fn: function () { }
        }
        for (var k in _config) {
            if (config[k]) {
                _config[k] = config[k]
            }
        }
        util.renderConfirm(_config)
    }
}

if (typeof module !== 'undefined' && typeof module.exports !== 'undefined') {
    module.exports = Notify
} else {
    window.Notify = Notify
}