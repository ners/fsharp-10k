namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5003 = Foo of Foo5002 | Bar

[<RequireQualifiedAccess>]
module Foo5003 =
    let foo: Foo5003 = Foo5003.Foo Foo5002.foo
