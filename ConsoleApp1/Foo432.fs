namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo432 = Foo of Foo431 | Bar

[<RequireQualifiedAccess>]
module Foo432 =
    let foo: Foo432 = Foo432.Foo Foo431.foo
