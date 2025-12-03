namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4178 = Foo of Foo4177 | Bar

[<RequireQualifiedAccess>]
module Foo4178 =
    let foo: Foo4178 = Foo4178.Foo Foo4177.foo
