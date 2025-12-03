namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3554 = Foo of Foo3553 | Bar

[<RequireQualifiedAccess>]
module Foo3554 =
    let foo: Foo3554 = Foo3554.Foo Foo3553.foo
