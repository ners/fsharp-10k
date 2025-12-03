namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2355 = Foo of Foo2354 | Bar

[<RequireQualifiedAccess>]
module Foo2355 =
    let foo: Foo2355 = Foo2355.Foo Foo2354.foo
