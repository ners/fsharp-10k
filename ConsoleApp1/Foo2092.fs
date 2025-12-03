namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2092 = Foo of Foo2091 | Bar

[<RequireQualifiedAccess>]
module Foo2092 =
    let foo: Foo2092 = Foo2092.Foo Foo2091.foo
