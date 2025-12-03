namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6752 = Foo of Foo6751 | Bar

[<RequireQualifiedAccess>]
module Foo6752 =
    let foo: Foo6752 = Foo6752.Foo Foo6751.foo
