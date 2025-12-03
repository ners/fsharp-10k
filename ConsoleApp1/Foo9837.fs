namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9837 = Foo of Foo9836 | Bar

[<RequireQualifiedAccess>]
module Foo9837 =
    let foo: Foo9837 = Foo9837.Foo Foo9836.foo
