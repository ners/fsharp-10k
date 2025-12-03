namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7854 = Foo of Foo7853 | Bar

[<RequireQualifiedAccess>]
module Foo7854 =
    let foo: Foo7854 = Foo7854.Foo Foo7853.foo
