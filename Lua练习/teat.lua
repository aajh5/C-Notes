A ={}
function A:new(name,age)
    local obj ={
        name = name,
        age = age
    }
    return obj
end

function A:Add(a,b)
    return a+b
end
B ={}
function B:new(name,age)
    local obj ={
        name = name,
        age = age
    }
    setmetatable(obj,self)
    self.__index = self
    return obj
end

function B:Add(a,b)
    return a+b
end
local a = A:new("alice",12)
local b = B:new("Bob",15)
-- print(a:Add(1,2))
print(b:Add(1,2))
