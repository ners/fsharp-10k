namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5147 = Foo of Foo5146 | Bar

[<RequireQualifiedAccess>]
module Foo5147 =
    let foo: Foo5147 = Foo5147.Foo Foo5146.foo
