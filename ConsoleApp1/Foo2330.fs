namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2330 = Foo of Foo2329 | Bar

[<RequireQualifiedAccess>]
module Foo2330 =
    let foo: Foo2330 = Foo2330.Foo Foo2329.foo
