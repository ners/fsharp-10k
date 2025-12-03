namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo519 = Foo of Foo518 | Bar

[<RequireQualifiedAccess>]
module Foo519 =
    let foo: Foo519 = Foo519.Foo Foo518.foo
