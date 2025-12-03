namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo401 = Foo of Foo400 | Bar

[<RequireQualifiedAccess>]
module Foo401 =
    let foo: Foo401 = Foo401.Foo Foo400.foo
