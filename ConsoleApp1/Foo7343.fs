namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7343 = Foo of Foo7342 | Bar

[<RequireQualifiedAccess>]
module Foo7343 =
    let foo: Foo7343 = Foo7343.Foo Foo7342.foo
