namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9040 = Foo of Foo9039 | Bar

[<RequireQualifiedAccess>]
module Foo9040 =
    let foo: Foo9040 = Foo9040.Foo Foo9039.foo
