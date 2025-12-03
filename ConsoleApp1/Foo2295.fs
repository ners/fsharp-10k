namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2295 = Foo of Foo2294 | Bar

[<RequireQualifiedAccess>]
module Foo2295 =
    let foo: Foo2295 = Foo2295.Foo Foo2294.foo
