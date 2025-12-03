namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8376 = Foo of Foo8375 | Bar

[<RequireQualifiedAccess>]
module Foo8376 =
    let foo: Foo8376 = Foo8376.Foo Foo8375.foo
