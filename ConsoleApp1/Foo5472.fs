namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5472 = Foo of Foo5471 | Bar

[<RequireQualifiedAccess>]
module Foo5472 =
    let foo: Foo5472 = Foo5472.Foo Foo5471.foo
