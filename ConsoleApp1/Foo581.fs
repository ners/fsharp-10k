namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo581 = Foo of Foo580 | Bar

[<RequireQualifiedAccess>]
module Foo581 =
    let foo: Foo581 = Foo581.Foo Foo580.foo
