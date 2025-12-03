namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo465 = Foo of Foo464 | Bar

[<RequireQualifiedAccess>]
module Foo465 =
    let foo: Foo465 = Foo465.Foo Foo464.foo
