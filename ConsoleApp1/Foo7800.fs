namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7800 = Foo of Foo7799 | Bar

[<RequireQualifiedAccess>]
module Foo7800 =
    let foo: Foo7800 = Foo7800.Foo Foo7799.foo
