namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9896 = Foo of Foo9895 | Bar

[<RequireQualifiedAccess>]
module Foo9896 =
    let foo: Foo9896 = Foo9896.Foo Foo9895.foo
