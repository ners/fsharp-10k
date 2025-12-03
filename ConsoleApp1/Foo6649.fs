namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6649 = Foo of Foo6648 | Bar

[<RequireQualifiedAccess>]
module Foo6649 =
    let foo: Foo6649 = Foo6649.Foo Foo6648.foo
