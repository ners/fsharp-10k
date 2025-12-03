namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3836 = Foo of Foo3835 | Bar

[<RequireQualifiedAccess>]
module Foo3836 =
    let foo: Foo3836 = Foo3836.Foo Foo3835.foo
