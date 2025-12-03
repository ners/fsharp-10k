namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7712 = Foo of Foo7711 | Bar

[<RequireQualifiedAccess>]
module Foo7712 =
    let foo: Foo7712 = Foo7712.Foo Foo7711.foo
