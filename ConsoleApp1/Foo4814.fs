namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4814 = Foo of Foo4813 | Bar

[<RequireQualifiedAccess>]
module Foo4814 =
    let foo: Foo4814 = Foo4814.Foo Foo4813.foo
