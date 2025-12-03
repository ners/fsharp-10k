namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2738 = Foo of Foo2737 | Bar

[<RequireQualifiedAccess>]
module Foo2738 =
    let foo: Foo2738 = Foo2738.Foo Foo2737.foo
