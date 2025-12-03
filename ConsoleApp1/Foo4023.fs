namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4023 = Foo of Foo4022 | Bar

[<RequireQualifiedAccess>]
module Foo4023 =
    let foo: Foo4023 = Foo4023.Foo Foo4022.foo
