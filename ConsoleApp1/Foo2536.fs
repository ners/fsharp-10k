namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2536 = Foo of Foo2535 | Bar

[<RequireQualifiedAccess>]
module Foo2536 =
    let foo: Foo2536 = Foo2536.Foo Foo2535.foo
