namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8513 = Foo of Foo8512 | Bar

[<RequireQualifiedAccess>]
module Foo8513 =
    let foo: Foo8513 = Foo8513.Foo Foo8512.foo
