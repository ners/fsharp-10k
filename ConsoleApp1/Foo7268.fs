namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7268 = Foo of Foo7267 | Bar

[<RequireQualifiedAccess>]
module Foo7268 =
    let foo: Foo7268 = Foo7268.Foo Foo7267.foo
