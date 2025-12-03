namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7663 = Foo of Foo7662 | Bar

[<RequireQualifiedAccess>]
module Foo7663 =
    let foo: Foo7663 = Foo7663.Foo Foo7662.foo
