namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1883 = Foo of Foo1882 | Bar

[<RequireQualifiedAccess>]
module Foo1883 =
    let foo: Foo1883 = Foo1883.Foo Foo1882.foo
