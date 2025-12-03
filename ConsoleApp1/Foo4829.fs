namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4829 = Foo of Foo4828 | Bar

[<RequireQualifiedAccess>]
module Foo4829 =
    let foo: Foo4829 = Foo4829.Foo Foo4828.foo
