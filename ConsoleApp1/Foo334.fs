namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo334 = Foo of Foo333 | Bar

[<RequireQualifiedAccess>]
module Foo334 =
    let foo: Foo334 = Foo334.Foo Foo333.foo
