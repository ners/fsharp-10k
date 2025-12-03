namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2778 = Foo of Foo2777 | Bar

[<RequireQualifiedAccess>]
module Foo2778 =
    let foo: Foo2778 = Foo2778.Foo Foo2777.foo
