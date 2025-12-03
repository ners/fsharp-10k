namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7943 = Foo of Foo7942 | Bar

[<RequireQualifiedAccess>]
module Foo7943 =
    let foo: Foo7943 = Foo7943.Foo Foo7942.foo
