namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4459 = Foo of Foo4458 | Bar

[<RequireQualifiedAccess>]
module Foo4459 =
    let foo: Foo4459 = Foo4459.Foo Foo4458.foo
