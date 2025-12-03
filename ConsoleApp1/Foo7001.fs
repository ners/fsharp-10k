namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7001 = Foo of Foo7000 | Bar

[<RequireQualifiedAccess>]
module Foo7001 =
    let foo: Foo7001 = Foo7001.Foo Foo7000.foo
