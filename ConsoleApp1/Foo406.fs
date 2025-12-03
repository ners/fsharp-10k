namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo406 = Foo of Foo405 | Bar

[<RequireQualifiedAccess>]
module Foo406 =
    let foo: Foo406 = Foo406.Foo Foo405.foo
