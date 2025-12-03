namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1999 = Foo of Foo1998 | Bar

[<RequireQualifiedAccess>]
module Foo1999 =
    let foo: Foo1999 = Foo1999.Foo Foo1998.foo
