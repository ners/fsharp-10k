namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo862 = Foo of Foo861 | Bar

[<RequireQualifiedAccess>]
module Foo862 =
    let foo: Foo862 = Foo862.Foo Foo861.foo
