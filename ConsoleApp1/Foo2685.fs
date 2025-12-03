namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2685 = Foo of Foo2684 | Bar

[<RequireQualifiedAccess>]
module Foo2685 =
    let foo: Foo2685 = Foo2685.Foo Foo2684.foo
