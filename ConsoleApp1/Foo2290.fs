namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2290 = Foo of Foo2289 | Bar

[<RequireQualifiedAccess>]
module Foo2290 =
    let foo: Foo2290 = Foo2290.Foo Foo2289.foo
