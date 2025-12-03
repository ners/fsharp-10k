namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2570 = Foo of Foo2569 | Bar

[<RequireQualifiedAccess>]
module Foo2570 =
    let foo: Foo2570 = Foo2570.Foo Foo2569.foo
