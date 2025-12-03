namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7624 = Foo of Foo7623 | Bar

[<RequireQualifiedAccess>]
module Foo7624 =
    let foo: Foo7624 = Foo7624.Foo Foo7623.foo
