namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo498 = Foo of Foo497 | Bar

[<RequireQualifiedAccess>]
module Foo498 =
    let foo: Foo498 = Foo498.Foo Foo497.foo
