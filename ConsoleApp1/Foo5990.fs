namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5990 = Foo of Foo5989 | Bar

[<RequireQualifiedAccess>]
module Foo5990 =
    let foo: Foo5990 = Foo5990.Foo Foo5989.foo
