namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7706 = Foo of Foo7705 | Bar

[<RequireQualifiedAccess>]
module Foo7706 =
    let foo: Foo7706 = Foo7706.Foo Foo7705.foo
