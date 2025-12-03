namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo604 = Foo of Foo603 | Bar

[<RequireQualifiedAccess>]
module Foo604 =
    let foo: Foo604 = Foo604.Foo Foo603.foo
