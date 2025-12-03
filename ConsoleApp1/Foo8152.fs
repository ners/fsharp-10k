namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8152 = Foo of Foo8151 | Bar

[<RequireQualifiedAccess>]
module Foo8152 =
    let foo: Foo8152 = Foo8152.Foo Foo8151.foo
