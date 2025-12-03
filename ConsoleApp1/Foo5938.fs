namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5938 = Foo of Foo5937 | Bar

[<RequireQualifiedAccess>]
module Foo5938 =
    let foo: Foo5938 = Foo5938.Foo Foo5937.foo
