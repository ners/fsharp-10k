namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8141 = Foo of Foo8140 | Bar

[<RequireQualifiedAccess>]
module Foo8141 =
    let foo: Foo8141 = Foo8141.Foo Foo8140.foo
