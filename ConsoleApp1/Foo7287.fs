namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7287 = Foo of Foo7286 | Bar

[<RequireQualifiedAccess>]
module Foo7287 =
    let foo: Foo7287 = Foo7287.Foo Foo7286.foo
