namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5444 = Foo of Foo5443 | Bar

[<RequireQualifiedAccess>]
module Foo5444 =
    let foo: Foo5444 = Foo5444.Foo Foo5443.foo
