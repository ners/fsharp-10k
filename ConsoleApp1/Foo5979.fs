namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5979 = Foo of Foo5978 | Bar

[<RequireQualifiedAccess>]
module Foo5979 =
    let foo: Foo5979 = Foo5979.Foo Foo5978.foo
