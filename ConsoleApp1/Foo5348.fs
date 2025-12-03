namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5348 = Foo of Foo5347 | Bar

[<RequireQualifiedAccess>]
module Foo5348 =
    let foo: Foo5348 = Foo5348.Foo Foo5347.foo
