namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6966 = Foo of Foo6965 | Bar

[<RequireQualifiedAccess>]
module Foo6966 =
    let foo: Foo6966 = Foo6966.Foo Foo6965.foo
