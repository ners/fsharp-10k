namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7707 = Foo of Foo7706 | Bar

[<RequireQualifiedAccess>]
module Foo7707 =
    let foo: Foo7707 = Foo7707.Foo Foo7706.foo
