namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7509 = Foo of Foo7508 | Bar

[<RequireQualifiedAccess>]
module Foo7509 =
    let foo: Foo7509 = Foo7509.Foo Foo7508.foo
