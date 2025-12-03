namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4022 = Foo of Foo4021 | Bar

[<RequireQualifiedAccess>]
module Foo4022 =
    let foo: Foo4022 = Foo4022.Foo Foo4021.foo
