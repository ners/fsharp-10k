namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4792 = Foo of Foo4791 | Bar

[<RequireQualifiedAccess>]
module Foo4792 =
    let foo: Foo4792 = Foo4792.Foo Foo4791.foo
