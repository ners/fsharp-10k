namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3823 = Foo of Foo3822 | Bar

[<RequireQualifiedAccess>]
module Foo3823 =
    let foo: Foo3823 = Foo3823.Foo Foo3822.foo
