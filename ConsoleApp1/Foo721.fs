namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo721 = Foo of Foo720 | Bar

[<RequireQualifiedAccess>]
module Foo721 =
    let foo: Foo721 = Foo721.Foo Foo720.foo
