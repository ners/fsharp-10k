namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2012 = Foo of Foo2011 | Bar

[<RequireQualifiedAccess>]
module Foo2012 =
    let foo: Foo2012 = Foo2012.Foo Foo2011.foo
