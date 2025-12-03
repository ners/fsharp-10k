namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1264 = Foo of Foo1263 | Bar

[<RequireQualifiedAccess>]
module Foo1264 =
    let foo: Foo1264 = Foo1264.Foo Foo1263.foo
