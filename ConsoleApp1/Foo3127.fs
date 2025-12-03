namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3127 = Foo of Foo3126 | Bar

[<RequireQualifiedAccess>]
module Foo3127 =
    let foo: Foo3127 = Foo3127.Foo Foo3126.foo
