namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1321 = Foo of Foo1320 | Bar

[<RequireQualifiedAccess>]
module Foo1321 =
    let foo: Foo1321 = Foo1321.Foo Foo1320.foo
