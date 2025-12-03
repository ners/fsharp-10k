namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3822 = Foo of Foo3821 | Bar

[<RequireQualifiedAccess>]
module Foo3822 =
    let foo: Foo3822 = Foo3822.Foo Foo3821.foo
