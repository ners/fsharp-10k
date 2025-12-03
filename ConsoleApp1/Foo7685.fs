namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7685 = Foo of Foo7684 | Bar

[<RequireQualifiedAccess>]
module Foo7685 =
    let foo: Foo7685 = Foo7685.Foo Foo7684.foo
