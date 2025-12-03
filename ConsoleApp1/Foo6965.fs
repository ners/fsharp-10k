namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6965 = Foo of Foo6964 | Bar

[<RequireQualifiedAccess>]
module Foo6965 =
    let foo: Foo6965 = Foo6965.Foo Foo6964.foo
