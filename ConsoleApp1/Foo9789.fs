namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9789 = Foo of Foo9788 | Bar

[<RequireQualifiedAccess>]
module Foo9789 =
    let foo: Foo9789 = Foo9789.Foo Foo9788.foo
