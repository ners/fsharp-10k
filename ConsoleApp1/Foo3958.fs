namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3958 = Foo of Foo3957 | Bar

[<RequireQualifiedAccess>]
module Foo3958 =
    let foo: Foo3958 = Foo3958.Foo Foo3957.foo
