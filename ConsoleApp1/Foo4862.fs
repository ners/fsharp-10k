namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4862 = Foo of Foo4861 | Bar

[<RequireQualifiedAccess>]
module Foo4862 =
    let foo: Foo4862 = Foo4862.Foo Foo4861.foo
