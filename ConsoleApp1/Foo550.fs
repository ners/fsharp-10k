namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo550 = Foo of Foo549 | Bar

[<RequireQualifiedAccess>]
module Foo550 =
    let foo: Foo550 = Foo550.Foo Foo549.foo
