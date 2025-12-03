namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4923 = Foo of Foo4922 | Bar

[<RequireQualifiedAccess>]
module Foo4923 =
    let foo: Foo4923 = Foo4923.Foo Foo4922.foo
