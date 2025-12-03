namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2690 = Foo of Foo2689 | Bar

[<RequireQualifiedAccess>]
module Foo2690 =
    let foo: Foo2690 = Foo2690.Foo Foo2689.foo
