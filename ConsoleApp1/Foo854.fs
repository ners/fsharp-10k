namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo854 = Foo of Foo853 | Bar

[<RequireQualifiedAccess>]
module Foo854 =
    let foo: Foo854 = Foo854.Foo Foo853.foo
