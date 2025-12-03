namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7220 = Foo of Foo7219 | Bar

[<RequireQualifiedAccess>]
module Foo7220 =
    let foo: Foo7220 = Foo7220.Foo Foo7219.foo
