namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7339 = Foo of Foo7338 | Bar

[<RequireQualifiedAccess>]
module Foo7339 =
    let foo: Foo7339 = Foo7339.Foo Foo7338.foo
