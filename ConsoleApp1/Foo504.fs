namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo504 = Foo of Foo503 | Bar

[<RequireQualifiedAccess>]
module Foo504 =
    let foo: Foo504 = Foo504.Foo Foo503.foo
