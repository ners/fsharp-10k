namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5655 = Foo of Foo5654 | Bar

[<RequireQualifiedAccess>]
module Foo5655 =
    let foo: Foo5655 = Foo5655.Foo Foo5654.foo
