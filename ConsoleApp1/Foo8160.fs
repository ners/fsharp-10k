namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8160 = Foo of Foo8159 | Bar

[<RequireQualifiedAccess>]
module Foo8160 =
    let foo: Foo8160 = Foo8160.Foo Foo8159.foo
