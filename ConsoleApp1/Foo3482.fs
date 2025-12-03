namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3482 = Foo of Foo3481 | Bar

[<RequireQualifiedAccess>]
module Foo3482 =
    let foo: Foo3482 = Foo3482.Foo Foo3481.foo
