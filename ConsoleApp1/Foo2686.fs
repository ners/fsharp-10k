namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2686 = Foo of Foo2685 | Bar

[<RequireQualifiedAccess>]
module Foo2686 =
    let foo: Foo2686 = Foo2686.Foo Foo2685.foo
