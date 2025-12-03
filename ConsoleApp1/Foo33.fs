namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo33 = Foo of Foo32 | Bar

[<RequireQualifiedAccess>]
module Foo33 =
    let foo: Foo33 = Foo33.Foo Foo32.foo
