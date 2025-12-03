namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3412 = Foo of Foo3411 | Bar

[<RequireQualifiedAccess>]
module Foo3412 =
    let foo: Foo3412 = Foo3412.Foo Foo3411.foo
