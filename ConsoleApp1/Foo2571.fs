namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2571 = Foo of Foo2570 | Bar

[<RequireQualifiedAccess>]
module Foo2571 =
    let foo: Foo2571 = Foo2571.Foo Foo2570.foo
