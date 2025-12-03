namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5955 = Foo of Foo5954 | Bar

[<RequireQualifiedAccess>]
module Foo5955 =
    let foo: Foo5955 = Foo5955.Foo Foo5954.foo
