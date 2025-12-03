namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo733 = Foo of Foo732 | Bar

[<RequireQualifiedAccess>]
module Foo733 =
    let foo: Foo733 = Foo733.Foo Foo732.foo
