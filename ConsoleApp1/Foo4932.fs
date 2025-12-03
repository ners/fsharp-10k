namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4932 = Foo of Foo4931 | Bar

[<RequireQualifiedAccess>]
module Foo4932 =
    let foo: Foo4932 = Foo4932.Foo Foo4931.foo
