namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2004 = Foo of Foo2003 | Bar

[<RequireQualifiedAccess>]
module Foo2004 =
    let foo: Foo2004 = Foo2004.Foo Foo2003.foo
