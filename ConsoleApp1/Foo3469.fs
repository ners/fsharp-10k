namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3469 = Foo of Foo3468 | Bar

[<RequireQualifiedAccess>]
module Foo3469 =
    let foo: Foo3469 = Foo3469.Foo Foo3468.foo
