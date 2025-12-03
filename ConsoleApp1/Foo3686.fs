namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3686 = Foo of Foo3685 | Bar

[<RequireQualifiedAccess>]
module Foo3686 =
    let foo: Foo3686 = Foo3686.Foo Foo3685.foo
