namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3357 = Foo of Foo3356 | Bar

[<RequireQualifiedAccess>]
module Foo3357 =
    let foo: Foo3357 = Foo3357.Foo Foo3356.foo
