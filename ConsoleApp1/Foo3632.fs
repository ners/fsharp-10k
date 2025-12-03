namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3632 = Foo of Foo3631 | Bar

[<RequireQualifiedAccess>]
module Foo3632 =
    let foo: Foo3632 = Foo3632.Foo Foo3631.foo
