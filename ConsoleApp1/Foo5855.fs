namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5855 = Foo of Foo5854 | Bar

[<RequireQualifiedAccess>]
module Foo5855 =
    let foo: Foo5855 = Foo5855.Foo Foo5854.foo
