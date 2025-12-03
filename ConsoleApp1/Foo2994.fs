namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2994 = Foo of Foo2993 | Bar

[<RequireQualifiedAccess>]
module Foo2994 =
    let foo: Foo2994 = Foo2994.Foo Foo2993.foo
