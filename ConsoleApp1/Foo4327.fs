namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4327 = Foo of Foo4326 | Bar

[<RequireQualifiedAccess>]
module Foo4327 =
    let foo: Foo4327 = Foo4327.Foo Foo4326.foo
