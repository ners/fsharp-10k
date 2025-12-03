namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5607 = Foo of Foo5606 | Bar

[<RequireQualifiedAccess>]
module Foo5607 =
    let foo: Foo5607 = Foo5607.Foo Foo5606.foo
