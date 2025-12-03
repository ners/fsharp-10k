namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3041 = Foo of Foo3040 | Bar

[<RequireQualifiedAccess>]
module Foo3041 =
    let foo: Foo3041 = Foo3041.Foo Foo3040.foo
