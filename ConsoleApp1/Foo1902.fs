namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1902 = Foo of Foo1901 | Bar

[<RequireQualifiedAccess>]
module Foo1902 =
    let foo: Foo1902 = Foo1902.Foo Foo1901.foo
