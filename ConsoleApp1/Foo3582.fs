namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3582 = Foo of Foo3581 | Bar

[<RequireQualifiedAccess>]
module Foo3582 =
    let foo: Foo3582 = Foo3582.Foo Foo3581.foo
