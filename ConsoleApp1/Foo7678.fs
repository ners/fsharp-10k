namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7678 = Foo of Foo7677 | Bar

[<RequireQualifiedAccess>]
module Foo7678 =
    let foo: Foo7678 = Foo7678.Foo Foo7677.foo
