namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo598 = Foo of Foo597 | Bar

[<RequireQualifiedAccess>]
module Foo598 =
    let foo: Foo598 = Foo598.Foo Foo597.foo
