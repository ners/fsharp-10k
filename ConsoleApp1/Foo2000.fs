namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2000 = Foo of Foo1999 | Bar

[<RequireQualifiedAccess>]
module Foo2000 =
    let foo: Foo2000 = Foo2000.Foo Foo1999.foo
