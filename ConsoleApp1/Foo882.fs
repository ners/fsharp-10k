namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo882 = Foo of Foo881 | Bar

[<RequireQualifiedAccess>]
module Foo882 =
    let foo: Foo882 = Foo882.Foo Foo881.foo
