namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2856 = Foo of Foo2855 | Bar

[<RequireQualifiedAccess>]
module Foo2856 =
    let foo: Foo2856 = Foo2856.Foo Foo2855.foo
