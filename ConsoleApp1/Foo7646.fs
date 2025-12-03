namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7646 = Foo of Foo7645 | Bar

[<RequireQualifiedAccess>]
module Foo7646 =
    let foo: Foo7646 = Foo7646.Foo Foo7645.foo
