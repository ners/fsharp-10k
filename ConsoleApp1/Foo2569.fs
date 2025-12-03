namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2569 = Foo of Foo2568 | Bar

[<RequireQualifiedAccess>]
module Foo2569 =
    let foo: Foo2569 = Foo2569.Foo Foo2568.foo
