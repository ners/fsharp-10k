namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9819 = Foo of Foo9818 | Bar

[<RequireQualifiedAccess>]
module Foo9819 =
    let foo: Foo9819 = Foo9819.Foo Foo9818.foo
