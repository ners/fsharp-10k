namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7452 = Foo of Foo7451 | Bar

[<RequireQualifiedAccess>]
module Foo7452 =
    let foo: Foo7452 = Foo7452.Foo Foo7451.foo
