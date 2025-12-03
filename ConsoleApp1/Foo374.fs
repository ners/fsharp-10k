namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo374 = Foo of Foo373 | Bar

[<RequireQualifiedAccess>]
module Foo374 =
    let foo: Foo374 = Foo374.Foo Foo373.foo
