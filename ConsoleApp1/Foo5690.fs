namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5690 = Foo of Foo5689 | Bar

[<RequireQualifiedAccess>]
module Foo5690 =
    let foo: Foo5690 = Foo5690.Foo Foo5689.foo
