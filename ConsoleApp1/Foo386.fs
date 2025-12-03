namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo386 = Foo of Foo385 | Bar

[<RequireQualifiedAccess>]
module Foo386 =
    let foo: Foo386 = Foo386.Foo Foo385.foo
