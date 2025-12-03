namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5914 = Foo of Foo5913 | Bar

[<RequireQualifiedAccess>]
module Foo5914 =
    let foo: Foo5914 = Foo5914.Foo Foo5913.foo
