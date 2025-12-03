namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8634 = Foo of Foo8633 | Bar

[<RequireQualifiedAccess>]
module Foo8634 =
    let foo: Foo8634 = Foo8634.Foo Foo8633.foo
