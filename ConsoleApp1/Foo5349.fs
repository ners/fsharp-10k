namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5349 = Foo of Foo5348 | Bar

[<RequireQualifiedAccess>]
module Foo5349 =
    let foo: Foo5349 = Foo5349.Foo Foo5348.foo
