namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo881 = Foo of Foo880 | Bar

[<RequireQualifiedAccess>]
module Foo881 =
    let foo: Foo881 = Foo881.Foo Foo880.foo
