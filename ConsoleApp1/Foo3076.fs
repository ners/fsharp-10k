namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3076 = Foo of Foo3075 | Bar

[<RequireQualifiedAccess>]
module Foo3076 =
    let foo: Foo3076 = Foo3076.Foo Foo3075.foo
