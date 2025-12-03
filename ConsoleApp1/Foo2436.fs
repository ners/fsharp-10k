namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2436 = Foo of Foo2435 | Bar

[<RequireQualifiedAccess>]
module Foo2436 =
    let foo: Foo2436 = Foo2436.Foo Foo2435.foo
