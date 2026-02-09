// 正则表达式基础知识点

// 1. 字符匹配
console.log('=== 字符匹配 ===');
console.log(/./.test('a'));  // true - 任意单个字符
console.log(/\d/.test('5'));  // true - 数字 [0-9]
console.log(/\D/.test('a'));  // true - 非数字 [^0-9]
console.log(/\w/.test('a'));  // true - 单词字符 [a-zA-Z0-9_]
console.log(/\W/.test('-'));  // true - 非单词字符
console.log(/\s/.test(' '));  // true - 空白字符
console.log(/\S/.test('a'));  // true - 非空白字符

// 2. 字符类
console.log('\n=== 字符类 ===');
console.log(/[abc]/.test('a'));  // true - 匹配a、b或c
console.log(/[^abc]/.test('d'));  // true - 匹配除a、b、c之外
console.log(/[a-z]/.test('a'));  // true - 小写字母
console.log(/[A-Z]/.test('A'));  // true - 大写字母
console.log(/[0-9]/.test('5'));  // true - 数字

// 3. 量词
console.log('\n=== 量词 ===');
console.log(/a*/.test(''));     // true - 0次或多次
console.log(/a+/.test('a'));    // true - 1次或多次
console.log(/a?/.test('a'));    // true - 0次或1次
console.log(/a{3}/.test('aaa')); // true - 恰好3次
console.log(/a{2,}/.test('aa')); // true - 至少2次
console.log(/a{2,4}/.test('aaa')); // true - 2到4次

// 4. 边界匹配
console.log('\n=== 边界匹配 ===');
console.log(/^a/.test('abc'));   // true - 字符串开头
console.log(/c$/.test('abc'));   // true - 字符串结尾
console.log(/\bword\b/.test('word')); // true - 单词边界

// 5. 分组和选择
console.log('\n=== 分组和选择 ===');
console.log(/(ab)+/.test('abab')); // true - 分组
console.log(/a|b/.test('a'));     // true - 或运算

// 6. 实用示例
console.log('\n=== 实用示例 ===');

// 验证手机号
const phoneRegex = /^1[3-9]\d{9}$/;
console.log('手机号验证:', phoneRegex.test('19136018905')); // true

// 验证邮箱
const emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
console.log('邮箱验证:', emailRegex.test('test@example.com')); // true

// 匹配日期 YYYY-MM-DD
const dateRegex = /^\d{4}-\d{2}-\d{2}$/;
console.log('日期验证:', dateRegex.test('2024-01-01')); // true

// 提取数字
console.log('提取数字:', 'abc123def456'.match(/\d+/g)); // ['123', '456']

// 替换
console.log('替换:', 'abc123'.replace(/\d+/, 'X')); // abcX

// 分离字母和数字
const separateRegex = /(\d)(?=\D)|(\D)(?=\d)/g;
console.log('分离字母和数字:', 'H3LL0W0RLD'.replace(separateRegex, '$1$2-')); // H-3-LL-0-W-0-RLD