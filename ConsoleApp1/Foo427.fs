namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo427 = Foo of Foo426 | Bar

[<RequireQualifiedAccess>]
module Foo427 =
    let foo: Foo427 = Foo427.Foo Foo426.foo
