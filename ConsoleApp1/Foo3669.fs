namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3669 = Foo of Foo3668 | Bar

[<RequireQualifiedAccess>]
module Foo3669 =
    let foo: Foo3669 = Foo3669.Foo Foo3668.foo
