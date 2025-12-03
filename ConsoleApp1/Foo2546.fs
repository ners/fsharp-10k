namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2546 = Foo of Foo2545 | Bar

[<RequireQualifiedAccess>]
module Foo2546 =
    let foo: Foo2546 = Foo2546.Foo Foo2545.foo
