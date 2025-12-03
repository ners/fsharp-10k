namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2547 = Foo of Foo2546 | Bar

[<RequireQualifiedAccess>]
module Foo2547 =
    let foo: Foo2547 = Foo2547.Foo Foo2546.foo
