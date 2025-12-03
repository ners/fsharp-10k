namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3705 = Foo of Foo3704 | Bar

[<RequireQualifiedAccess>]
module Foo3705 =
    let foo: Foo3705 = Foo3705.Foo Foo3704.foo
