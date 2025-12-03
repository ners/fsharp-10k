namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2434 = Foo of Foo2433 | Bar

[<RequireQualifiedAccess>]
module Foo2434 =
    let foo: Foo2434 = Foo2434.Foo Foo2433.foo
