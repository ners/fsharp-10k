namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8721 = Foo of Foo8720 | Bar

[<RequireQualifiedAccess>]
module Foo8721 =
    let foo: Foo8721 = Foo8721.Foo Foo8720.foo
