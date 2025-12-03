namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3990 = Foo of Foo3989 | Bar

[<RequireQualifiedAccess>]
module Foo3990 =
    let foo: Foo3990 = Foo3990.Foo Foo3989.foo
