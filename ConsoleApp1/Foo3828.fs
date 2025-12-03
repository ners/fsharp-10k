namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3828 = Foo of Foo3827 | Bar

[<RequireQualifiedAccess>]
module Foo3828 =
    let foo: Foo3828 = Foo3828.Foo Foo3827.foo
