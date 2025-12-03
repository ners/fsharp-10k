namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7850 = Foo of Foo7849 | Bar

[<RequireQualifiedAccess>]
module Foo7850 =
    let foo: Foo7850 = Foo7850.Foo Foo7849.foo
