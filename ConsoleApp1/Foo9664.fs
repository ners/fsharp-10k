namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9664 = Foo of Foo9663 | Bar

[<RequireQualifiedAccess>]
module Foo9664 =
    let foo: Foo9664 = Foo9664.Foo Foo9663.foo
