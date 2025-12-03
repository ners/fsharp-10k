namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7710 = Foo of Foo7709 | Bar

[<RequireQualifiedAccess>]
module Foo7710 =
    let foo: Foo7710 = Foo7710.Foo Foo7709.foo
