namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1541 = Foo of Foo1540 | Bar

[<RequireQualifiedAccess>]
module Foo1541 =
    let foo: Foo1541 = Foo1541.Foo Foo1540.foo
