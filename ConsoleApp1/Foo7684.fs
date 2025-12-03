namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7684 = Foo of Foo7683 | Bar

[<RequireQualifiedAccess>]
module Foo7684 =
    let foo: Foo7684 = Foo7684.Foo Foo7683.foo
