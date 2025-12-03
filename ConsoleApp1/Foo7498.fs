namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7498 = Foo of Foo7497 | Bar

[<RequireQualifiedAccess>]
module Foo7498 =
    let foo: Foo7498 = Foo7498.Foo Foo7497.foo
