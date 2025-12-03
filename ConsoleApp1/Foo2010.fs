namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2010 = Foo of Foo2009 | Bar

[<RequireQualifiedAccess>]
module Foo2010 =
    let foo: Foo2010 = Foo2010.Foo Foo2009.foo
