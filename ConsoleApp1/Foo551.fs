namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo551 = Foo of Foo550 | Bar

[<RequireQualifiedAccess>]
module Foo551 =
    let foo: Foo551 = Foo551.Foo Foo550.foo
