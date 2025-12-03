namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2017 = Foo of Foo2016 | Bar

[<RequireQualifiedAccess>]
module Foo2017 =
    let foo: Foo2017 = Foo2017.Foo Foo2016.foo
