namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9015 = Foo of Foo9014 | Bar

[<RequireQualifiedAccess>]
module Foo9015 =
    let foo: Foo9015 = Foo9015.Foo Foo9014.foo
