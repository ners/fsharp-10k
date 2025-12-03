namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2623 = Foo of Foo2622 | Bar

[<RequireQualifiedAccess>]
module Foo2623 =
    let foo: Foo2623 = Foo2623.Foo Foo2622.foo
