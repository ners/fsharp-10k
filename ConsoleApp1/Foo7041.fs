namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7041 = Foo of Foo7040 | Bar

[<RequireQualifiedAccess>]
module Foo7041 =
    let foo: Foo7041 = Foo7041.Foo Foo7040.foo
