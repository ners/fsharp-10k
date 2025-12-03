namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9994 = Foo of Foo9993 | Bar

[<RequireQualifiedAccess>]
module Foo9994 =
    let foo: Foo9994 = Foo9994.Foo Foo9993.foo
