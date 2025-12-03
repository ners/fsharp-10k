namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3459 = Foo of Foo3458 | Bar

[<RequireQualifiedAccess>]
module Foo3459 =
    let foo: Foo3459 = Foo3459.Foo Foo3458.foo
