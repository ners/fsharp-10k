namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9999 = Foo of Foo9998 | Bar

[<RequireQualifiedAccess>]
module Foo9999 =
    let foo: Foo9999 = Foo9999.Foo Foo9998.foo
