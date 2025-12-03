namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2611 = Foo of Foo2610 | Bar

[<RequireQualifiedAccess>]
module Foo2611 =
    let foo: Foo2611 = Foo2611.Foo Foo2610.foo
