namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7491 = Foo of Foo7490 | Bar

[<RequireQualifiedAccess>]
module Foo7491 =
    let foo: Foo7491 = Foo7491.Foo Foo7490.foo
