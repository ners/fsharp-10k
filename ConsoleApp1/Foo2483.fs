namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2483 = Foo of Foo2482 | Bar

[<RequireQualifiedAccess>]
module Foo2483 =
    let foo: Foo2483 = Foo2483.Foo Foo2482.foo
