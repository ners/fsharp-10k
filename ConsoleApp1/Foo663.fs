namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo663 = Foo of Foo662 | Bar

[<RequireQualifiedAccess>]
module Foo663 =
    let foo: Foo663 = Foo663.Foo Foo662.foo
