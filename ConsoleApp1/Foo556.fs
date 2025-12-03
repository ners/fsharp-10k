namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo556 = Foo of Foo555 | Bar

[<RequireQualifiedAccess>]
module Foo556 =
    let foo: Foo556 = Foo556.Foo Foo555.foo
