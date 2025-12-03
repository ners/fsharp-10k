namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo520 = Foo of Foo519 | Bar

[<RequireQualifiedAccess>]
module Foo520 =
    let foo: Foo520 = Foo520.Foo Foo519.foo
