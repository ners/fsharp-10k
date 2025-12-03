namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3281 = Foo of Foo3280 | Bar

[<RequireQualifiedAccess>]
module Foo3281 =
    let foo: Foo3281 = Foo3281.Foo Foo3280.foo
