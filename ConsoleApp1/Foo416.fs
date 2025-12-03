namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo416 = Foo of Foo415 | Bar

[<RequireQualifiedAccess>]
module Foo416 =
    let foo: Foo416 = Foo416.Foo Foo415.foo
