namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9061 = Foo of Foo9060 | Bar

[<RequireQualifiedAccess>]
module Foo9061 =
    let foo: Foo9061 = Foo9061.Foo Foo9060.foo
