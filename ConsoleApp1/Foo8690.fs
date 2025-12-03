namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8690 = Foo of Foo8689 | Bar

[<RequireQualifiedAccess>]
module Foo8690 =
    let foo: Foo8690 = Foo8690.Foo Foo8689.foo
