namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5002 = Foo of Foo5001 | Bar

[<RequireQualifiedAccess>]
module Foo5002 =
    let foo: Foo5002 = Foo5002.Foo Foo5001.foo
