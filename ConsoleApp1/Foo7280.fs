namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7280 = Foo of Foo7279 | Bar

[<RequireQualifiedAccess>]
module Foo7280 =
    let foo: Foo7280 = Foo7280.Foo Foo7279.foo
