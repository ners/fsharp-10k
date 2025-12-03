namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo765 = Foo of Foo764 | Bar

[<RequireQualifiedAccess>]
module Foo765 =
    let foo: Foo765 = Foo765.Foo Foo764.foo
