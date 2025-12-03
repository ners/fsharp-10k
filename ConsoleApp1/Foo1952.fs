namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1952 = Foo of Foo1951 | Bar

[<RequireQualifiedAccess>]
module Foo1952 =
    let foo: Foo1952 = Foo1952.Foo Foo1951.foo
