namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7642 = Foo of Foo7641 | Bar

[<RequireQualifiedAccess>]
module Foo7642 =
    let foo: Foo7642 = Foo7642.Foo Foo7641.foo
