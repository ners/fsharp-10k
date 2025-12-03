namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7489 = Foo of Foo7488 | Bar

[<RequireQualifiedAccess>]
module Foo7489 =
    let foo: Foo7489 = Foo7489.Foo Foo7488.foo
