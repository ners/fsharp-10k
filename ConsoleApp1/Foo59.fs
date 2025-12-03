namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo59 = Foo of Foo58 | Bar

[<RequireQualifiedAccess>]
module Foo59 =
    let foo: Foo59 = Foo59.Foo Foo58.foo
