namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3706 = Foo of Foo3705 | Bar

[<RequireQualifiedAccess>]
module Foo3706 =
    let foo: Foo3706 = Foo3706.Foo Foo3705.foo
