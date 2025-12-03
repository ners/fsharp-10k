namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2596 = Foo of Foo2595 | Bar

[<RequireQualifiedAccess>]
module Foo2596 =
    let foo: Foo2596 = Foo2596.Foo Foo2595.foo
