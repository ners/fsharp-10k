namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7246 = Foo of Foo7245 | Bar

[<RequireQualifiedAccess>]
module Foo7246 =
    let foo: Foo7246 = Foo7246.Foo Foo7245.foo
