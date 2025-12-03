namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo856 = Foo of Foo855 | Bar

[<RequireQualifiedAccess>]
module Foo856 =
    let foo: Foo856 = Foo856.Foo Foo855.foo
