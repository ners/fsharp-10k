namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3607 = Foo of Foo3606 | Bar

[<RequireQualifiedAccess>]
module Foo3607 =
    let foo: Foo3607 = Foo3607.Foo Foo3606.foo
