namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9105 = Foo of Foo9104 | Bar

[<RequireQualifiedAccess>]
module Foo9105 =
    let foo: Foo9105 = Foo9105.Foo Foo9104.foo
