namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3991 = Foo of Foo3990 | Bar

[<RequireQualifiedAccess>]
module Foo3991 =
    let foo: Foo3991 = Foo3991.Foo Foo3990.foo
