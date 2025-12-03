namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5057 = Foo of Foo5056 | Bar

[<RequireQualifiedAccess>]
module Foo5057 =
    let foo: Foo5057 = Foo5057.Foo Foo5056.foo
