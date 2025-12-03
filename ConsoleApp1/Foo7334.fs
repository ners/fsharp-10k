namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7334 = Foo of Foo7333 | Bar

[<RequireQualifiedAccess>]
module Foo7334 =
    let foo: Foo7334 = Foo7334.Foo Foo7333.foo
