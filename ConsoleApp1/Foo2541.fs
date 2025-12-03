namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2541 = Foo of Foo2540 | Bar

[<RequireQualifiedAccess>]
module Foo2541 =
    let foo: Foo2541 = Foo2541.Foo Foo2540.foo
