namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7433 = Foo of Foo7432 | Bar

[<RequireQualifiedAccess>]
module Foo7433 =
    let foo: Foo7433 = Foo7433.Foo Foo7432.foo
