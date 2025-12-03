namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo357 = Foo of Foo356 | Bar

[<RequireQualifiedAccess>]
module Foo357 =
    let foo: Foo357 = Foo357.Foo Foo356.foo
