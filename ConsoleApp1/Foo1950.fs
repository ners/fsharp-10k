namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1950 = Foo of Foo1949 | Bar

[<RequireQualifiedAccess>]
module Foo1950 =
    let foo: Foo1950 = Foo1950.Foo Foo1949.foo
