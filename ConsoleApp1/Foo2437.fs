namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2437 = Foo of Foo2436 | Bar

[<RequireQualifiedAccess>]
module Foo2437 =
    let foo: Foo2437 = Foo2437.Foo Foo2436.foo
