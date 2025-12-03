namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6184 = Foo of Foo6183 | Bar

[<RequireQualifiedAccess>]
module Foo6184 =
    let foo: Foo6184 = Foo6184.Foo Foo6183.foo
