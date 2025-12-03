namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7033 = Foo of Foo7032 | Bar

[<RequireQualifiedAccess>]
module Foo7033 =
    let foo: Foo7033 = Foo7033.Foo Foo7032.foo
