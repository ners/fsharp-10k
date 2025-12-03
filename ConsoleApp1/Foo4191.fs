namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4191 = Foo of Foo4190 | Bar

[<RequireQualifiedAccess>]
module Foo4191 =
    let foo: Foo4191 = Foo4191.Foo Foo4190.foo
