namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6739 = Foo of Foo6738 | Bar

[<RequireQualifiedAccess>]
module Foo6739 =
    let foo: Foo6739 = Foo6739.Foo Foo6738.foo
