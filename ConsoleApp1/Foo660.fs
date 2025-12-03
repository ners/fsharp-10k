namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo660 = Foo of Foo659 | Bar

[<RequireQualifiedAccess>]
module Foo660 =
    let foo: Foo660 = Foo660.Foo Foo659.foo
