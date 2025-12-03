namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3473 = Foo of Foo3472 | Bar

[<RequireQualifiedAccess>]
module Foo3473 =
    let foo: Foo3473 = Foo3473.Foo Foo3472.foo
