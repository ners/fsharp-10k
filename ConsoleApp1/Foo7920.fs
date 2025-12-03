namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7920 = Foo of Foo7919 | Bar

[<RequireQualifiedAccess>]
module Foo7920 =
    let foo: Foo7920 = Foo7920.Foo Foo7919.foo
