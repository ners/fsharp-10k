namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo358 = Foo of Foo357 | Bar

[<RequireQualifiedAccess>]
module Foo358 =
    let foo: Foo358 = Foo358.Foo Foo357.foo
