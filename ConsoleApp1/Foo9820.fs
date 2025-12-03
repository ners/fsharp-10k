namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9820 = Foo of Foo9819 | Bar

[<RequireQualifiedAccess>]
module Foo9820 =
    let foo: Foo9820 = Foo9820.Foo Foo9819.foo
