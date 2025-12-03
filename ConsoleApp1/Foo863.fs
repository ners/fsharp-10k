namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo863 = Foo of Foo862 | Bar

[<RequireQualifiedAccess>]
module Foo863 =
    let foo: Foo863 = Foo863.Foo Foo862.foo
