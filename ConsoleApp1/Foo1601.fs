namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1601 = Foo of Foo1600 | Bar

[<RequireQualifiedAccess>]
module Foo1601 =
    let foo: Foo1601 = Foo1601.Foo Foo1600.foo
