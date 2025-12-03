namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7664 = Foo of Foo7663 | Bar

[<RequireQualifiedAccess>]
module Foo7664 =
    let foo: Foo7664 = Foo7664.Foo Foo7663.foo
