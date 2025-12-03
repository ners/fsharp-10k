namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3601 = Foo of Foo3600 | Bar

[<RequireQualifiedAccess>]
module Foo3601 =
    let foo: Foo3601 = Foo3601.Foo Foo3600.foo
