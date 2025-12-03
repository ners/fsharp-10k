namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo216 = Foo of Foo215 | Bar

[<RequireQualifiedAccess>]
module Foo216 =
    let foo: Foo216 = Foo216.Foo Foo215.foo
