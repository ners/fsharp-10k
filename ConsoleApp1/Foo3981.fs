namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3981 = Foo of Foo3980 | Bar

[<RequireQualifiedAccess>]
module Foo3981 =
    let foo: Foo3981 = Foo3981.Foo Foo3980.foo
