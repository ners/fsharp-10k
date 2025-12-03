namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1894 = Foo of Foo1893 | Bar

[<RequireQualifiedAccess>]
module Foo1894 =
    let foo: Foo1894 = Foo1894.Foo Foo1893.foo
