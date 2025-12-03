namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2737 = Foo of Foo2736 | Bar

[<RequireQualifiedAccess>]
module Foo2737 =
    let foo: Foo2737 = Foo2737.Foo Foo2736.foo
