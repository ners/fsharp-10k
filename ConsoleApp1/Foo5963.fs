namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5963 = Foo of Foo5962 | Bar

[<RequireQualifiedAccess>]
module Foo5963 =
    let foo: Foo5963 = Foo5963.Foo Foo5962.foo
