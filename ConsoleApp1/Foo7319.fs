namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7319 = Foo of Foo7318 | Bar

[<RequireQualifiedAccess>]
module Foo7319 =
    let foo: Foo7319 = Foo7319.Foo Foo7318.foo
