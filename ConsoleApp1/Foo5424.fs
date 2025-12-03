namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5424 = Foo of Foo5423 | Bar

[<RequireQualifiedAccess>]
module Foo5424 =
    let foo: Foo5424 = Foo5424.Foo Foo5423.foo
