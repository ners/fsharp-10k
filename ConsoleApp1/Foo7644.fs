namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7644 = Foo of Foo7643 | Bar

[<RequireQualifiedAccess>]
module Foo7644 =
    let foo: Foo7644 = Foo7644.Foo Foo7643.foo
