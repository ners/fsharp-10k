namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo230 = Foo of Foo229 | Bar

[<RequireQualifiedAccess>]
module Foo230 =
    let foo: Foo230 = Foo230.Foo Foo229.foo
