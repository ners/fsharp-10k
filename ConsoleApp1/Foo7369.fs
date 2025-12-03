namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7369 = Foo of Foo7368 | Bar

[<RequireQualifiedAccess>]
module Foo7369 =
    let foo: Foo7369 = Foo7369.Foo Foo7368.foo
