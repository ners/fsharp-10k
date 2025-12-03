namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8088 = Foo of Foo8087 | Bar

[<RequireQualifiedAccess>]
module Foo8088 =
    let foo: Foo8088 = Foo8088.Foo Foo8087.foo
