namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3427 = Foo of Foo3426 | Bar

[<RequireQualifiedAccess>]
module Foo3427 =
    let foo: Foo3427 = Foo3427.Foo Foo3426.foo
