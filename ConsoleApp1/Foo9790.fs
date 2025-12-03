namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9790 = Foo of Foo9789 | Bar

[<RequireQualifiedAccess>]
module Foo9790 =
    let foo: Foo9790 = Foo9790.Foo Foo9789.foo
