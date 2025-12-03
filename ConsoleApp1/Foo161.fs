namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo161 = Foo of Foo160 | Bar

[<RequireQualifiedAccess>]
module Foo161 =
    let foo: Foo161 = Foo161.Foo Foo160.foo
