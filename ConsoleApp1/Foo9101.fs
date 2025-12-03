namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9101 = Foo of Foo9100 | Bar

[<RequireQualifiedAccess>]
module Foo9101 =
    let foo: Foo9101 = Foo9101.Foo Foo9100.foo
