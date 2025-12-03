namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7370 = Foo of Foo7369 | Bar

[<RequireQualifiedAccess>]
module Foo7370 =
    let foo: Foo7370 = Foo7370.Foo Foo7369.foo
