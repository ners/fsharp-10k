namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5856 = Foo of Foo5855 | Bar

[<RequireQualifiedAccess>]
module Foo5856 =
    let foo: Foo5856 = Foo5856.Foo Foo5855.foo
