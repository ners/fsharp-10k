namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7902 = Foo of Foo7901 | Bar

[<RequireQualifiedAccess>]
module Foo7902 =
    let foo: Foo7902 = Foo7902.Foo Foo7901.foo
