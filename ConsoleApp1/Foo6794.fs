namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6794 = Foo of Foo6793 | Bar

[<RequireQualifiedAccess>]
module Foo6794 =
    let foo: Foo6794 = Foo6794.Foo Foo6793.foo
