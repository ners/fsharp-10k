namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2014 = Foo of Foo2013 | Bar

[<RequireQualifiedAccess>]
module Foo2014 =
    let foo: Foo2014 = Foo2014.Foo Foo2013.foo
