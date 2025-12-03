namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8375 = Foo of Foo8374 | Bar

[<RequireQualifiedAccess>]
module Foo8375 =
    let foo: Foo8375 = Foo8375.Foo Foo8374.foo
