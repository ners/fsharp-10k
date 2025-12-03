namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7622 = Foo of Foo7621 | Bar

[<RequireQualifiedAccess>]
module Foo7622 =
    let foo: Foo7622 = Foo7622.Foo Foo7621.foo
