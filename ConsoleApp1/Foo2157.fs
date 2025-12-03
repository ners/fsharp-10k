namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2157 = Foo of Foo2156 | Bar

[<RequireQualifiedAccess>]
module Foo2157 =
    let foo: Foo2157 = Foo2157.Foo Foo2156.foo
