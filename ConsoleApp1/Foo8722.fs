namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8722 = Foo of Foo8721 | Bar

[<RequireQualifiedAccess>]
module Foo8722 =
    let foo: Foo8722 = Foo8722.Foo Foo8721.foo
