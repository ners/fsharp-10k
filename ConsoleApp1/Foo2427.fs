namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2427 = Foo of Foo2426 | Bar

[<RequireQualifiedAccess>]
module Foo2427 =
    let foo: Foo2427 = Foo2427.Foo Foo2426.foo
