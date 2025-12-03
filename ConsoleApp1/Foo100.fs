namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo100 = Foo of Foo99 | Bar

[<RequireQualifiedAccess>]
module Foo100 =
    let foo: Foo100 = Foo100.Foo Foo99.foo
