namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2897 = Foo of Foo2896 | Bar

[<RequireQualifiedAccess>]
module Foo2897 =
    let foo: Foo2897 = Foo2897.Foo Foo2896.foo
