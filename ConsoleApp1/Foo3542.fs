namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3542 = Foo of Foo3541 | Bar

[<RequireQualifiedAccess>]
module Foo3542 =
    let foo: Foo3542 = Foo3542.Foo Foo3541.foo
