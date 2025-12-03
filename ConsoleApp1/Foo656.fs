namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo656 = Foo of Foo655 | Bar

[<RequireQualifiedAccess>]
module Foo656 =
    let foo: Foo656 = Foo656.Foo Foo655.foo
