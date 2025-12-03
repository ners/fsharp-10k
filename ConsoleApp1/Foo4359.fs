namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4359 = Foo of Foo4358 | Bar

[<RequireQualifiedAccess>]
module Foo4359 =
    let foo: Foo4359 = Foo4359.Foo Foo4358.foo
