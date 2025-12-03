namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7002 = Foo of Foo7001 | Bar

[<RequireQualifiedAccess>]
module Foo7002 =
    let foo: Foo7002 = Foo7002.Foo Foo7001.foo
