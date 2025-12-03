namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4828 = Foo of Foo4827 | Bar

[<RequireQualifiedAccess>]
module Foo4828 =
    let foo: Foo4828 = Foo4828.Foo Foo4827.foo
