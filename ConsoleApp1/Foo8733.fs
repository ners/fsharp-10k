namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8733 = Foo of Foo8732 | Bar

[<RequireQualifiedAccess>]
module Foo8733 =
    let foo: Foo8733 = Foo8733.Foo Foo8732.foo
