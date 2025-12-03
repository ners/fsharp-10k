namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2006 = Foo of Foo2005 | Bar

[<RequireQualifiedAccess>]
module Foo2006 =
    let foo: Foo2006 = Foo2006.Foo Foo2005.foo
