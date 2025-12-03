namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2759 = Foo of Foo2758 | Bar

[<RequireQualifiedAccess>]
module Foo2759 =
    let foo: Foo2759 = Foo2759.Foo Foo2758.foo
