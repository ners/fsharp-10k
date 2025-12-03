namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7488 = Foo of Foo7487 | Bar

[<RequireQualifiedAccess>]
module Foo7488 =
    let foo: Foo7488 = Foo7488.Foo Foo7487.foo
