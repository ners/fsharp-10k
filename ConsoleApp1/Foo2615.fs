namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2615 = Foo of Foo2614 | Bar

[<RequireQualifiedAccess>]
module Foo2615 =
    let foo: Foo2615 = Foo2615.Foo Foo2614.foo
