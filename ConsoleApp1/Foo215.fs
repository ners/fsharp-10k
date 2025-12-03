namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo215 = Foo of Foo214 | Bar

[<RequireQualifiedAccess>]
module Foo215 =
    let foo: Foo215 = Foo215.Foo Foo214.foo
