namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7248 = Foo of Foo7247 | Bar

[<RequireQualifiedAccess>]
module Foo7248 =
    let foo: Foo7248 = Foo7248.Foo Foo7247.foo
