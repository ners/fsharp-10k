namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8857 = Foo of Foo8856 | Bar

[<RequireQualifiedAccess>]
module Foo8857 =
    let foo: Foo8857 = Foo8857.Foo Foo8856.foo
