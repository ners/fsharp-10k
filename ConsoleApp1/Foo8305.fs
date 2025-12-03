namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8305 = Foo of Foo8304 | Bar

[<RequireQualifiedAccess>]
module Foo8305 =
    let foo: Foo8305 = Foo8305.Foo Foo8304.foo
