namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3227 = Foo of Foo3226 | Bar

[<RequireQualifiedAccess>]
module Foo3227 =
    let foo: Foo3227 = Foo3227.Foo Foo3226.foo
