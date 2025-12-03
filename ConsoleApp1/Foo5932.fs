namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5932 = Foo of Foo5931 | Bar

[<RequireQualifiedAccess>]
module Foo5932 =
    let foo: Foo5932 = Foo5932.Foo Foo5931.foo
