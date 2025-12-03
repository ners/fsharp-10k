namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6682 = Foo of Foo6681 | Bar

[<RequireQualifiedAccess>]
module Foo6682 =
    let foo: Foo6682 = Foo6682.Foo Foo6681.foo
