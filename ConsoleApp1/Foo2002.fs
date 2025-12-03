namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2002 = Foo of Foo2001 | Bar

[<RequireQualifiedAccess>]
module Foo2002 =
    let foo: Foo2002 = Foo2002.Foo Foo2001.foo
