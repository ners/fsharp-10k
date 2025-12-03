namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6721 = Foo of Foo6720 | Bar

[<RequireQualifiedAccess>]
module Foo6721 =
    let foo: Foo6721 = Foo6721.Foo Foo6720.foo
