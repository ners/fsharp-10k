namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9016 = Foo of Foo9015 | Bar

[<RequireQualifiedAccess>]
module Foo9016 =
    let foo: Foo9016 = Foo9016.Foo Foo9015.foo
