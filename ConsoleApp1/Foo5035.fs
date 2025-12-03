namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5035 = Foo of Foo5034 | Bar

[<RequireQualifiedAccess>]
module Foo5035 =
    let foo: Foo5035 = Foo5035.Foo Foo5034.foo
