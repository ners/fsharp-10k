namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1265 = Foo of Foo1264 | Bar

[<RequireQualifiedAccess>]
module Foo1265 =
    let foo: Foo1265 = Foo1265.Foo Foo1264.foo
