namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5543 = Foo of Foo5542 | Bar

[<RequireQualifiedAccess>]
module Foo5543 =
    let foo: Foo5543 = Foo5543.Foo Foo5542.foo
