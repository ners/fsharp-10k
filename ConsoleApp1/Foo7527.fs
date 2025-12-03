namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7527 = Foo of Foo7526 | Bar

[<RequireQualifiedAccess>]
module Foo7527 =
    let foo: Foo7527 = Foo7527.Foo Foo7526.foo
