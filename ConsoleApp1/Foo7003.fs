namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7003 = Foo of Foo7002 | Bar

[<RequireQualifiedAccess>]
module Foo7003 =
    let foo: Foo7003 = Foo7003.Foo Foo7002.foo
