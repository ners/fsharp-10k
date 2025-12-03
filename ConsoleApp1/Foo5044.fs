namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5044 = Foo of Foo5043 | Bar

[<RequireQualifiedAccess>]
module Foo5044 =
    let foo: Foo5044 = Foo5044.Foo Foo5043.foo
