namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3497 = Foo of Foo3496 | Bar

[<RequireQualifiedAccess>]
module Foo3497 =
    let foo: Foo3497 = Foo3497.Foo Foo3496.foo
