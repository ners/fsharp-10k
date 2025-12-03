namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2015 = Foo of Foo2014 | Bar

[<RequireQualifiedAccess>]
module Foo2015 =
    let foo: Foo2015 = Foo2015.Foo Foo2014.foo
