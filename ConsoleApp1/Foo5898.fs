namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5898 = Foo of Foo5897 | Bar

[<RequireQualifiedAccess>]
module Foo5898 =
    let foo: Foo5898 = Foo5898.Foo Foo5897.foo
