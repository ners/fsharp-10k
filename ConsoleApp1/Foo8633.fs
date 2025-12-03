namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8633 = Foo of Foo8632 | Bar

[<RequireQualifiedAccess>]
module Foo8633 =
    let foo: Foo8633 = Foo8633.Foo Foo8632.foo
