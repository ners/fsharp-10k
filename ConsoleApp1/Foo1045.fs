namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1045 = Foo of Foo1044 | Bar

[<RequireQualifiedAccess>]
module Foo1045 =
    let foo: Foo1045 = Foo1045.Foo Foo1044.foo
