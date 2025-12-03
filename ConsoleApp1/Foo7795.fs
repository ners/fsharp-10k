namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7795 = Foo of Foo7794 | Bar

[<RequireQualifiedAccess>]
module Foo7795 =
    let foo: Foo7795 = Foo7795.Foo Foo7794.foo
