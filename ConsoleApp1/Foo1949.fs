namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1949 = Foo of Foo1948 | Bar

[<RequireQualifiedAccess>]
module Foo1949 =
    let foo: Foo1949 = Foo1949.Foo Foo1948.foo
