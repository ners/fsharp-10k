namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6321 = Foo of Foo6320 | Bar

[<RequireQualifiedAccess>]
module Foo6321 =
    let foo: Foo6321 = Foo6321.Foo Foo6320.foo
