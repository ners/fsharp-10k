namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8758 = Foo of Foo8757 | Bar

[<RequireQualifiedAccess>]
module Foo8758 =
    let foo: Foo8758 = Foo8758.Foo Foo8757.foo
