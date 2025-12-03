namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2522 = Foo of Foo2521 | Bar

[<RequireQualifiedAccess>]
module Foo2522 =
    let foo: Foo2522 = Foo2522.Foo Foo2521.foo
