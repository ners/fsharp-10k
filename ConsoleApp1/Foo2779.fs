namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2779 = Foo of Foo2778 | Bar

[<RequireQualifiedAccess>]
module Foo2779 =
    let foo: Foo2779 = Foo2779.Foo Foo2778.foo
