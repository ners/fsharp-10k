namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo722 = Foo of Foo721 | Bar

[<RequireQualifiedAccess>]
module Foo722 =
    let foo: Foo722 = Foo722.Foo Foo721.foo
