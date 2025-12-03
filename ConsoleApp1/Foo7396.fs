namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7396 = Foo of Foo7395 | Bar

[<RequireQualifiedAccess>]
module Foo7396 =
    let foo: Foo7396 = Foo7396.Foo Foo7395.foo
