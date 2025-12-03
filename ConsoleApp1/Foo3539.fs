namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3539 = Foo of Foo3538 | Bar

[<RequireQualifiedAccess>]
module Foo3539 =
    let foo: Foo3539 = Foo3539.Foo Foo3538.foo
