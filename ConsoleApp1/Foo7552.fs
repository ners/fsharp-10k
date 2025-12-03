namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7552 = Foo of Foo7551 | Bar

[<RequireQualifiedAccess>]
module Foo7552 =
    let foo: Foo7552 = Foo7552.Foo Foo7551.foo
