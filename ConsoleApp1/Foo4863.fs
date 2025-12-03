namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4863 = Foo of Foo4862 | Bar

[<RequireQualifiedAccess>]
module Foo4863 =
    let foo: Foo4863 = Foo4863.Foo Foo4862.foo
