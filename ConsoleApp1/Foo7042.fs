namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7042 = Foo of Foo7041 | Bar

[<RequireQualifiedAccess>]
module Foo7042 =
    let foo: Foo7042 = Foo7042.Foo Foo7041.foo
