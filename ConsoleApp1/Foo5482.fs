namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5482 = Foo of Foo5481 | Bar

[<RequireQualifiedAccess>]
module Foo5482 =
    let foo: Foo5482 = Foo5482.Foo Foo5481.foo
