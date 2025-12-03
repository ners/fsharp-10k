namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9661 = Foo of Foo9660 | Bar

[<RequireQualifiedAccess>]
module Foo9661 =
    let foo: Foo9661 = Foo9661.Foo Foo9660.foo
