// 定义：this: Function 表示调用时 this 必须是 Function 类型
function example(obj) {
    console.log(this.name); // this 被识别为 Function 类型
    console.log(obj.name)
}

// 正确调用
example.call(function foo() {},{ name: "obj" }); // this 是函数，OK

// 错误调用（TypeScript 会报错）
example.call({ name: "obj" },{ name: "asda" }); // this 不是函数，类型错误
