namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7261 = Foo of Foo7260 | Bar

[<RequireQualifiedAccess>]
module Foo7261 =
    let foo: Foo7261 = Foo7261.Foo Foo7260.foo
