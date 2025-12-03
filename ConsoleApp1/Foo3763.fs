namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3763 = Foo of Foo3762 | Bar

[<RequireQualifiedAccess>]
module Foo3763 =
    let foo: Foo3763 = Foo3763.Foo Foo3762.foo
