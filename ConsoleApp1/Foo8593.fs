namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8593 = Foo of Foo8592 | Bar

[<RequireQualifiedAccess>]
module Foo8593 =
    let foo: Foo8593 = Foo8593.Foo Foo8592.foo
