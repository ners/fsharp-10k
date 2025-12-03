namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5931 = Foo of Foo5930 | Bar

[<RequireQualifiedAccess>]
module Foo5931 =
    let foo: Foo5931 = Foo5931.Foo Foo5930.foo
