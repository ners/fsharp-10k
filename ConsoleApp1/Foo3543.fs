namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3543 = Foo of Foo3542 | Bar

[<RequireQualifiedAccess>]
module Foo3543 =
    let foo: Foo3543 = Foo3543.Foo Foo3542.foo
