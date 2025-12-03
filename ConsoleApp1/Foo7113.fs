namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7113 = Foo of Foo7112 | Bar

[<RequireQualifiedAccess>]
module Foo7113 =
    let foo: Foo7113 = Foo7113.Foo Foo7112.foo
