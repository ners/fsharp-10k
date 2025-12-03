namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4050 = Foo of Foo4049 | Bar

[<RequireQualifiedAccess>]
module Foo4050 =
    let foo: Foo4050 = Foo4050.Foo Foo4049.foo
