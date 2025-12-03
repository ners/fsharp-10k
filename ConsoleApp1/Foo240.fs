namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo240 = Foo of Foo239 | Bar

[<RequireQualifiedAccess>]
module Foo240 =
    let foo: Foo240 = Foo240.Foo Foo239.foo
