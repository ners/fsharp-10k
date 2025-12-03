namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2716 = Foo of Foo2715 | Bar

[<RequireQualifiedAccess>]
module Foo2716 =
    let foo: Foo2716 = Foo2716.Foo Foo2715.foo
