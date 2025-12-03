namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4962 = Foo of Foo4961 | Bar

[<RequireQualifiedAccess>]
module Foo4962 =
    let foo: Foo4962 = Foo4962.Foo Foo4961.foo
