namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5043 = Foo of Foo5042 | Bar

[<RequireQualifiedAccess>]
module Foo5043 =
    let foo: Foo5043 = Foo5043.Foo Foo5042.foo
