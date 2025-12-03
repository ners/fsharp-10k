namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9484 = Foo of Foo9483 | Bar

[<RequireQualifiedAccess>]
module Foo9484 =
    let foo: Foo9484 = Foo9484.Foo Foo9483.foo
