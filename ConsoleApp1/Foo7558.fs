namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7558 = Foo of Foo7557 | Bar

[<RequireQualifiedAccess>]
module Foo7558 =
    let foo: Foo7558 = Foo7558.Foo Foo7557.foo
