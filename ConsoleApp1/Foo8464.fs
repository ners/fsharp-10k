namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8464 = Foo of Foo8463 | Bar

[<RequireQualifiedAccess>]
module Foo8464 =
    let foo: Foo8464 = Foo8464.Foo Foo8463.foo
