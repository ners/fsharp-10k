namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo46 = Foo of Foo45 | Bar

[<RequireQualifiedAccess>]
module Foo46 =
    let foo: Foo46 = Foo46.Foo Foo45.foo
