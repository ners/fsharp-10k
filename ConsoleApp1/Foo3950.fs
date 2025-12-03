namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3950 = Foo of Foo3949 | Bar

[<RequireQualifiedAccess>]
module Foo3950 =
    let foo: Foo3950 = Foo3950.Foo Foo3949.foo
