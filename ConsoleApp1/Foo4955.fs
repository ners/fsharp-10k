namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4955 = Foo of Foo4954 | Bar

[<RequireQualifiedAccess>]
module Foo4955 =
    let foo: Foo4955 = Foo4955.Foo Foo4954.foo
