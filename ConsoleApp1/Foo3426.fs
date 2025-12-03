namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3426 = Foo of Foo3425 | Bar

[<RequireQualifiedAccess>]
module Foo3426 =
    let foo: Foo3426 = Foo3426.Foo Foo3425.foo
