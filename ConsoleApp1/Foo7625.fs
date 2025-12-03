namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7625 = Foo of Foo7624 | Bar

[<RequireQualifiedAccess>]
module Foo7625 =
    let foo: Foo7625 = Foo7625.Foo Foo7624.foo
