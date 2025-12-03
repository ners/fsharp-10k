namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5357 = Foo of Foo5356 | Bar

[<RequireQualifiedAccess>]
module Foo5357 =
    let foo: Foo5357 = Foo5357.Foo Foo5356.foo
