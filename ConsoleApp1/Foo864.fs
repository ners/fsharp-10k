namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo864 = Foo of Foo863 | Bar

[<RequireQualifiedAccess>]
module Foo864 =
    let foo: Foo864 = Foo864.Foo Foo863.foo
