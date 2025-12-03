namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo441 = Foo of Foo440 | Bar

[<RequireQualifiedAccess>]
module Foo441 =
    let foo: Foo441 = Foo441.Foo Foo440.foo
