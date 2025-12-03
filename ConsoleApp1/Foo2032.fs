namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2032 = Foo of Foo2031 | Bar

[<RequireQualifiedAccess>]
module Foo2032 =
    let foo: Foo2032 = Foo2032.Foo Foo2031.foo
