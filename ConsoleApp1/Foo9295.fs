namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9295 = Foo of Foo9294 | Bar

[<RequireQualifiedAccess>]
module Foo9295 =
    let foo: Foo9295 = Foo9295.Foo Foo9294.foo
