namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5891 = Foo of Foo5890 | Bar

[<RequireQualifiedAccess>]
module Foo5891 =
    let foo: Foo5891 = Foo5891.Foo Foo5890.foo
