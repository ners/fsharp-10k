namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8386 = Foo of Foo8385 | Bar

[<RequireQualifiedAccess>]
module Foo8386 =
    let foo: Foo8386 = Foo8386.Foo Foo8385.foo
