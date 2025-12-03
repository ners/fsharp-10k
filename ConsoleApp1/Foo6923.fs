namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6923 = Foo of Foo6922 | Bar

[<RequireQualifiedAccess>]
module Foo6923 =
    let foo: Foo6923 = Foo6923.Foo Foo6922.foo
