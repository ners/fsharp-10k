namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2616 = Foo of Foo2615 | Bar

[<RequireQualifiedAccess>]
module Foo2616 =
    let foo: Foo2616 = Foo2616.Foo Foo2615.foo
