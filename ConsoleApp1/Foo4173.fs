namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4173 = Foo of Foo4172 | Bar

[<RequireQualifiedAccess>]
module Foo4173 =
    let foo: Foo4173 = Foo4173.Foo Foo4172.foo
