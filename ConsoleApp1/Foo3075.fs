namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3075 = Foo of Foo3074 | Bar

[<RequireQualifiedAccess>]
module Foo3075 =
    let foo: Foo3075 = Foo3075.Foo Foo3074.foo
