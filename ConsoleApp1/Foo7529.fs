namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7529 = Foo of Foo7528 | Bar

[<RequireQualifiedAccess>]
module Foo7529 =
    let foo: Foo7529 = Foo7529.Foo Foo7528.foo
