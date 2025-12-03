namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8357 = Foo of Foo8356 | Bar

[<RequireQualifiedAccess>]
module Foo8357 =
    let foo: Foo8357 = Foo8357.Foo Foo8356.foo
