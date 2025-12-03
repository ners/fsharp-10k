namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7216 = Foo of Foo7215 | Bar

[<RequireQualifiedAccess>]
module Foo7216 =
    let foo: Foo7216 = Foo7216.Foo Foo7215.foo
