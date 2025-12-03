namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5245 = Foo of Foo5244 | Bar

[<RequireQualifiedAccess>]
module Foo5245 =
    let foo: Foo5245 = Foo5245.Foo Foo5244.foo
