namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9806 = Foo of Foo9805 | Bar

[<RequireQualifiedAccess>]
module Foo9806 =
    let foo: Foo9806 = Foo9806.Foo Foo9805.foo
