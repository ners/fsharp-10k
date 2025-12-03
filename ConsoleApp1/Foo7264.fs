namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7264 = Foo of Foo7263 | Bar

[<RequireQualifiedAccess>]
module Foo7264 =
    let foo: Foo7264 = Foo7264.Foo Foo7263.foo
