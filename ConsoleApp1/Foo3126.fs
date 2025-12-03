namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3126 = Foo of Foo3125 | Bar

[<RequireQualifiedAccess>]
module Foo3126 =
    let foo: Foo3126 = Foo3126.Foo Foo3125.foo
