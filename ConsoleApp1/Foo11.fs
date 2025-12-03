namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo11 = Foo of Foo10 | Bar

[<RequireQualifiedAccess>]
module Foo11 =
    let foo: Foo11 = Foo11.Foo Foo10.foo
