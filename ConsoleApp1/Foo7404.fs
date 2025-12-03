namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7404 = Foo of Foo7403 | Bar

[<RequireQualifiedAccess>]
module Foo7404 =
    let foo: Foo7404 = Foo7404.Foo Foo7403.foo
