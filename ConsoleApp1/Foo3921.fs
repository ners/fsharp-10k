namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3921 = Foo of Foo3920 | Bar

[<RequireQualifiedAccess>]
module Foo3921 =
    let foo: Foo3921 = Foo3921.Foo Foo3920.foo
