namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5927 = Foo of Foo5926 | Bar

[<RequireQualifiedAccess>]
module Foo5927 =
    let foo: Foo5927 = Foo5927.Foo Foo5926.foo
