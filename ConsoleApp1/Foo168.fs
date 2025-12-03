namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo168 = Foo of Foo167 | Bar

[<RequireQualifiedAccess>]
module Foo168 =
    let foo: Foo168 = Foo168.Foo Foo167.foo
