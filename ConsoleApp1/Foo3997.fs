namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3997 = Foo of Foo3996 | Bar

[<RequireQualifiedAccess>]
module Foo3997 =
    let foo: Foo3997 = Foo3997.Foo Foo3996.foo
