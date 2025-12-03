namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9584 = Foo of Foo9583 | Bar

[<RequireQualifiedAccess>]
module Foo9584 =
    let foo: Foo9584 = Foo9584.Foo Foo9583.foo
