namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo232 = Foo of Foo231 | Bar

[<RequireQualifiedAccess>]
module Foo232 =
    let foo: Foo232 = Foo232.Foo Foo231.foo
