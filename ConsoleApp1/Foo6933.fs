namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6933 = Foo of Foo6932 | Bar

[<RequireQualifiedAccess>]
module Foo6933 =
    let foo: Foo6933 = Foo6933.Foo Foo6932.foo
