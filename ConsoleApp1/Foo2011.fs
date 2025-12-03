namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2011 = Foo of Foo2010 | Bar

[<RequireQualifiedAccess>]
module Foo2011 =
    let foo: Foo2011 = Foo2011.Foo Foo2010.foo
