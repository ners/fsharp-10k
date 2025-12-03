namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7505 = Foo of Foo7504 | Bar

[<RequireQualifiedAccess>]
module Foo7505 =
    let foo: Foo7505 = Foo7505.Foo Foo7504.foo
