namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3584 = Foo of Foo3583 | Bar

[<RequireQualifiedAccess>]
module Foo3584 =
    let foo: Foo3584 = Foo3584.Foo Foo3583.foo
