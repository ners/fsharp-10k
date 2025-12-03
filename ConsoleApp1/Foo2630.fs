namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2630 = Foo of Foo2629 | Bar

[<RequireQualifiedAccess>]
module Foo2630 =
    let foo: Foo2630 = Foo2630.Foo Foo2629.foo
