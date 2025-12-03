namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5926 = Foo of Foo5925 | Bar

[<RequireQualifiedAccess>]
module Foo5926 =
    let foo: Foo5926 = Foo5926.Foo Foo5925.foo
