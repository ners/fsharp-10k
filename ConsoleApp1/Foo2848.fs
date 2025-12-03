namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2848 = Foo of Foo2847 | Bar

[<RequireQualifiedAccess>]
module Foo2848 =
    let foo: Foo2848 = Foo2848.Foo Foo2847.foo
