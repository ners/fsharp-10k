namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4878 = Foo of Foo4877 | Bar

[<RequireQualifiedAccess>]
module Foo4878 =
    let foo: Foo4878 = Foo4878.Foo Foo4877.foo
