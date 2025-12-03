namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1951 = Foo of Foo1950 | Bar

[<RequireQualifiedAccess>]
module Foo1951 =
    let foo: Foo1951 = Foo1951.Foo Foo1950.foo
