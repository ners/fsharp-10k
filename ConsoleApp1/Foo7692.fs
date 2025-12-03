namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7692 = Foo of Foo7691 | Bar

[<RequireQualifiedAccess>]
module Foo7692 =
    let foo: Foo7692 = Foo7692.Foo Foo7691.foo
