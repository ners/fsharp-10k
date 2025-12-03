namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3370 = Foo of Foo3369 | Bar

[<RequireQualifiedAccess>]
module Foo3370 =
    let foo: Foo3370 = Foo3370.Foo Foo3369.foo
