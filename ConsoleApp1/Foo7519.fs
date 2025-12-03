namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7519 = Foo of Foo7518 | Bar

[<RequireQualifiedAccess>]
module Foo7519 =
    let foo: Foo7519 = Foo7519.Foo Foo7518.foo
