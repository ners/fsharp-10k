namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5870 = Foo of Foo5869 | Bar

[<RequireQualifiedAccess>]
module Foo5870 =
    let foo: Foo5870 = Foo5870.Foo Foo5869.foo
