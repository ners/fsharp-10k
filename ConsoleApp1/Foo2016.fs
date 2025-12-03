namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2016 = Foo of Foo2015 | Bar

[<RequireQualifiedAccess>]
module Foo2016 =
    let foo: Foo2016 = Foo2016.Foo Foo2015.foo
