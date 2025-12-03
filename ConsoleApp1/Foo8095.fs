namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8095 = Foo of Foo8094 | Bar

[<RequireQualifiedAccess>]
module Foo8095 =
    let foo: Foo8095 = Foo8095.Foo Foo8094.foo
