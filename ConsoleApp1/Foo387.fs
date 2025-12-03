namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo387 = Foo of Foo386 | Bar

[<RequireQualifiedAccess>]
module Foo387 =
    let foo: Foo387 = Foo387.Foo Foo386.foo
