namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7599 = Foo of Foo7598 | Bar

[<RequireQualifiedAccess>]
module Foo7599 =
    let foo: Foo7599 = Foo7599.Foo Foo7598.foo
