namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7556 = Foo of Foo7555 | Bar

[<RequireQualifiedAccess>]
module Foo7556 =
    let foo: Foo7556 = Foo7556.Foo Foo7555.foo
