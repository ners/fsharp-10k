namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2673 = Foo of Foo2672 | Bar

[<RequireQualifiedAccess>]
module Foo2673 =
    let foo: Foo2673 = Foo2673.Foo Foo2672.foo
