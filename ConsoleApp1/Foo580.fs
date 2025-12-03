namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo580 = Foo of Foo579 | Bar

[<RequireQualifiedAccess>]
module Foo580 =
    let foo: Foo580 = Foo580.Foo Foo579.foo
