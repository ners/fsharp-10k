namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo344 = Foo of Foo343 | Bar

[<RequireQualifiedAccess>]
module Foo344 =
    let foo: Foo344 = Foo344.Foo Foo343.foo
