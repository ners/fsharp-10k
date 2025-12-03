namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7725 = Foo of Foo7724 | Bar

[<RequireQualifiedAccess>]
module Foo7725 =
    let foo: Foo7725 = Foo7725.Foo Foo7724.foo
