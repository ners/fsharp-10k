namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8592 = Foo of Foo8591 | Bar

[<RequireQualifiedAccess>]
module Foo8592 =
    let foo: Foo8592 = Foo8592.Foo Foo8591.foo
