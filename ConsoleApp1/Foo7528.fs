namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7528 = Foo of Foo7527 | Bar

[<RequireQualifiedAccess>]
module Foo7528 =
    let foo: Foo7528 = Foo7528.Foo Foo7527.foo
