namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo448 = Foo of Foo447 | Bar

[<RequireQualifiedAccess>]
module Foo448 =
    let foo: Foo448 = Foo448.Foo Foo447.foo
