namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8054 = Foo of Foo8053 | Bar

[<RequireQualifiedAccess>]
module Foo8054 =
    let foo: Foo8054 = Foo8054.Foo Foo8053.foo
