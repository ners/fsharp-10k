namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7536 = Foo of Foo7535 | Bar

[<RequireQualifiedAccess>]
module Foo7536 =
    let foo: Foo7536 = Foo7536.Foo Foo7535.foo
