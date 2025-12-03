namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3555 = Foo of Foo3554 | Bar

[<RequireQualifiedAccess>]
module Foo3555 =
    let foo: Foo3555 = Foo3555.Foo Foo3554.foo
