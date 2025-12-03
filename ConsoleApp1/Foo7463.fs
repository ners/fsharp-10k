namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7463 = Foo of Foo7462 | Bar

[<RequireQualifiedAccess>]
module Foo7463 =
    let foo: Foo7463 = Foo7463.Foo Foo7462.foo
