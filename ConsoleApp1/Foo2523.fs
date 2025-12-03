namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2523 = Foo of Foo2522 | Bar

[<RequireQualifiedAccess>]
module Foo2523 =
    let foo: Foo2523 = Foo2523.Foo Foo2522.foo
