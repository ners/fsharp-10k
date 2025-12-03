namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3830 = Foo of Foo3829 | Bar

[<RequireQualifiedAccess>]
module Foo3830 =
    let foo: Foo3830 = Foo3830.Foo Foo3829.foo
