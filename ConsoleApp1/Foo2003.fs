namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2003 = Foo of Foo2002 | Bar

[<RequireQualifiedAccess>]
module Foo2003 =
    let foo: Foo2003 = Foo2003.Foo Foo2002.foo
