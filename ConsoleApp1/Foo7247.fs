namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7247 = Foo of Foo7246 | Bar

[<RequireQualifiedAccess>]
module Foo7247 =
    let foo: Foo7247 = Foo7247.Foo Foo7246.foo
