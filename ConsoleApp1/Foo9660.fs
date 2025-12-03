namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9660 = Foo of Foo9659 | Bar

[<RequireQualifiedAccess>]
module Foo9660 =
    let foo: Foo9660 = Foo9660.Foo Foo9659.foo
