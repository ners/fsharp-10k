namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2710 = Foo of Foo2709 | Bar

[<RequireQualifiedAccess>]
module Foo2710 =
    let foo: Foo2710 = Foo2710.Foo Foo2709.foo
