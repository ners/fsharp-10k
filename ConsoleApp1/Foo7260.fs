namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7260 = Foo of Foo7259 | Bar

[<RequireQualifiedAccess>]
module Foo7260 =
    let foo: Foo7260 = Foo7260.Foo Foo7259.foo
