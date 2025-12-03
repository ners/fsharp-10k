namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9897 = Foo of Foo9896 | Bar

[<RequireQualifiedAccess>]
module Foo9897 =
    let foo: Foo9897 = Foo9897.Foo Foo9896.foo
