namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6505 = Foo of Foo6504 | Bar

[<RequireQualifiedAccess>]
module Foo6505 =
    let foo: Foo6505 = Foo6505.Foo Foo6504.foo
