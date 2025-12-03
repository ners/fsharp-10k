namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4861 = Foo of Foo4860 | Bar

[<RequireQualifiedAccess>]
module Foo4861 =
    let foo: Foo4861 = Foo4861.Foo Foo4860.foo
