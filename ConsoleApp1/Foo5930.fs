namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5930 = Foo of Foo5929 | Bar

[<RequireQualifiedAccess>]
module Foo5930 =
    let foo: Foo5930 = Foo5930.Foo Foo5929.foo
