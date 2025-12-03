namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2013 = Foo of Foo2012 | Bar

[<RequireQualifiedAccess>]
module Foo2013 =
    let foo: Foo2013 = Foo2013.Foo Foo2012.foo
