namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4922 = Foo of Foo4921 | Bar

[<RequireQualifiedAccess>]
module Foo4922 =
    let foo: Foo4922 = Foo4922.Foo Foo4921.foo
