namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7600 = Foo of Foo7599 | Bar

[<RequireQualifiedAccess>]
module Foo7600 =
    let foo: Foo7600 = Foo7600.Foo Foo7599.foo
