namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1329 = Foo of Foo1328 | Bar

[<RequireQualifiedAccess>]
module Foo1329 =
    let foo: Foo1329 = Foo1329.Foo Foo1328.foo
